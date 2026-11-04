using MauiSecureBanking.Core.Models;

namespace MauiSecureBanking.Services;

public interface IBankingService
{
    Task<AccountSnapshot> GetSnapshotAsync(CancellationToken ct = default);
    Task<PixResult> SendPixAsync(PixRequest request, CancellationToken ct = default);
}
