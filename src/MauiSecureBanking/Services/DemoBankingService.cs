using MauiSecureBanking.Core.Models;

namespace MauiSecureBanking.Services;

/// <summary>In-memory synthetic data. Does not send money or connect to banks.</summary>
public sealed class DemoBankingService : IBankingService
{
    private readonly SemaphoreSlim _mutex = new(1, 1);
    private readonly List<BankingTransaction> _transactions =
    [
        new(Guid.Parse("7547582c-f7c6-4bb6-ae89-81c859ea8a11"),
            DateTimeOffset.UtcNow.AddDays(-1), "Recebimento de cliente", 1250m, TransactionKind.Credit),
        new(Guid.Parse("7547582c-f7c6-4bb6-ae89-81c859ea8a12"),
            DateTimeOffset.UtcNow.AddDays(-2), "Pagamento fornecedor", 320m, TransactionKind.Debit),
        new(Guid.Parse("7547582c-f7c6-4bb6-ae89-81c859ea8a13"),
            DateTimeOffset.UtcNow.AddDays(-3), "Serviços", 450m, TransactionKind.Credit)
    ];
    private decimal _balance = 6842.35m;

    public async Task<AccountSnapshot> GetSnapshotAsync(CancellationToken ct = default)
    {
        await _mutex.WaitAsync(ct);
        try { return new(_balance, _transactions.OrderByDescending(t => t.OccurredAt).ToArray()); }
        finally { _mutex.Release(); }
    }

    public async Task<PixResult> SendPixAsync(PixRequest request, CancellationToken ct = default)
    {
        await _mutex.WaitAsync(ct);
        try
        {
            string? error = PixRules.Validate(request, _balance);
            if (error is not null) return new(false, error);

            _balance -= request.Amount;
            _transactions.Add(new(Guid.NewGuid(), DateTimeOffset.UtcNow,
                $"Pix demonstrativo · {request.Recipient.Trim()}", request.Amount,
                TransactionKind.Debit));
            return new(true);
        }
        finally { _mutex.Release(); }
    }
}
