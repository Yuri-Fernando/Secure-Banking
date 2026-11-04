using MauiSecureBanking.Core.Models;
using MauiSecureBanking.Services;

namespace MauiSecureBanking.Core.Tests;

public sealed class DemoBankingServiceTests
{
    [Fact]
    public async Task Snapshot_Returns_Transactions_Newest_First()
    {
        var svc = new DemoBankingService();
        AccountSnapshot snap = await svc.GetSnapshotAsync();

        Assert.Equal(3, snap.Transactions.Count);
        Assert.Equal(snap.Transactions.OrderByDescending(t => t.OccurredAt), snap.Transactions);
    }

    [Fact]
    public async Task Valid_Pix_Debits_Balance_And_Records_Transaction()
    {
        var svc = new DemoBankingService();
        decimal before = (await svc.GetSnapshotAsync()).AvailableBalance;

        PixResult result = await svc.SendPixAsync(new PixRequest("Fornecedor", 100m));
        AccountSnapshot after = await svc.GetSnapshotAsync();

        Assert.True(result.Succeeded);
        Assert.Equal(before - 100m, after.AvailableBalance);
        Assert.Equal(4, after.Transactions.Count);
        Assert.Contains(after.Transactions, t => t.Kind == TransactionKind.Debit && t.Amount == 100m);
    }

    [Fact]
    public async Task Invalid_Pix_Does_Not_Change_State()
    {
        var svc = new DemoBankingService();
        AccountSnapshot before = await svc.GetSnapshotAsync();

        PixResult result = await svc.SendPixAsync(new PixRequest("Fornecedor", before.AvailableBalance + 0.01m));
        AccountSnapshot after = await svc.GetSnapshotAsync();

        Assert.False(result.Succeeded);
        Assert.Equal("Saldo insuficiente.", result.Error);
        Assert.Equal(before.AvailableBalance, after.AvailableBalance);
        Assert.Equal(before.Transactions.Count, after.Transactions.Count);
    }

    [Fact]
    public async Task Concurrent_Pix_Never_Overdraws_The_Account()
    {
        var svc = new DemoBankingService();
        decimal start = (await svc.GetSnapshotAsync()).AvailableBalance;

        PixResult[] results = await Task.WhenAll(
            Enumerable.Range(0, 200).Select(_ => svc.SendPixAsync(new PixRequest("Fornecedor", 100m))));
        int ok = results.Count(r => r.Succeeded);
        AccountSnapshot end = await svc.GetSnapshotAsync();

        Assert.Equal((int)(start / 100m), ok);              // 68 transferências de 100,00 cabem em 6.842,35
        Assert.Equal(start - ok * 100m, end.AvailableBalance);
        Assert.True(end.AvailableBalance >= 0m);
    }
}
