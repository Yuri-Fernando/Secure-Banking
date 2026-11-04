namespace MauiSecureBanking.Core.Models;

public enum TransactionKind { Credit, Debit }
public sealed record BankingTransaction(
    Guid Id, DateTimeOffset OccurredAt, string Description,
    decimal Amount, TransactionKind Kind);
public sealed record AccountSnapshot(decimal AvailableBalance,
    IReadOnlyList<BankingTransaction> Transactions);
public sealed record PixRequest(string Recipient, decimal Amount);
public sealed record PixResult(bool Succeeded, string? Error = null);

public static class PixRules
{
    public static string? Validate(PixRequest request, decimal balance)
    {
        if (string.IsNullOrWhiteSpace(request.Recipient)) return "Informe o destinatário.";
        if (request.Amount <= 0m) return "O valor precisa ser positivo.";
        if (decimal.Round(request.Amount, 2) != request.Amount) return "Use no máximo duas casas decimais.";
        if (request.Amount > balance) return "Saldo insuficiente.";
        return null;
    }
}
