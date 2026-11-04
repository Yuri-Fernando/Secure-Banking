using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using MauiSecureBanking.Core.Models;
using MauiSecureBanking.Services;

namespace MauiSecureBanking.ViewModels;

public sealed record TransactionRow(string Description, string Date, string Amount);

public sealed class DashboardViewModel : ObservableViewModel
{
    private static readonly CultureInfo Br = CultureInfo.GetCultureInfo("pt-BR");
    private readonly IBankingService _banking;
    private decimal _balance;
    private string _recipient = "Fornecedor Exemplo";
    private string _amountInput = "25,00";
    private bool _balanceVisible;
    private bool _isRefreshing;
    private bool _busy;
    private string _status = "Dados sintéticos — nenhuma operação bancária real.";

    public DashboardViewModel(IBankingService banking)
    {
        _banking = banking;
        RefreshCommand = new Command(async () => await RefreshAsync());
        SimulatePixCommand = new Command(async () => await SimulatePixAsync());
        ToggleBalanceCommand = new Command(() =>
        {
            BalanceVisible = !BalanceVisible;
        });
    }

    public ObservableCollection<TransactionRow> Transactions { get; } = [];
    public string Recipient { get => _recipient; set => SetProperty(ref _recipient, value); }
    public string AmountInput { get => _amountInput; set => SetProperty(ref _amountInput, value); }
    public ICommand RefreshCommand { get; }
    public ICommand SimulatePixCommand { get; }
    public ICommand ToggleBalanceCommand { get; }
    public bool BalanceVisible
    {
        get => _balanceVisible;
        set
        {
            if (SetProperty(ref _balanceVisible, value))
            {
                OnPropertyChanged(nameof(DisplayBalance));
                OnPropertyChanged(nameof(BalanceActionLabel));
            }
        }
    }
    public string DisplayBalance => BalanceVisible ? _balance.ToString("C", Br) : "R$ ••••••";
    public string BalanceActionLabel => BalanceVisible ? "Ocultar saldo" : "Mostrar saldo";
    public bool IsRefreshing { get => _isRefreshing; set => SetProperty(ref _isRefreshing, value); }
    public string Status { get => _status; private set => SetProperty(ref _status, value); }

    public async Task RefreshAsync()
    {
        if (_busy) return;
        _busy = true;
        IsRefreshing = true;
        try
        {
            AccountSnapshot snapshot = await _banking.GetSnapshotAsync();
            _balance = snapshot.AvailableBalance;
            OnPropertyChanged(nameof(DisplayBalance));
            Transactions.Clear();
            foreach (BankingTransaction t in snapshot.Transactions)
            {
                string prefix = t.Kind == TransactionKind.Debit ? "− " : "+ ";
                Transactions.Add(new(t.Description, t.OccurredAt.ToLocalTime().ToString("dd/MM/yyyy", Br),
                    prefix + t.Amount.ToString("C", Br)));
            }
        }
        catch (Exception)
        {
            // No token or financial data in messages/logs.
            Status = "Não foi possível atualizar os dados demonstrativos.";
        }
        finally
        {
            IsRefreshing = false;
            _busy = false;
        }
    }

    private async Task SimulatePixAsync()
    {
        if (_busy) return;
        if (!decimal.TryParse(AmountInput, NumberStyles.Number, Br, out decimal amount))
        {
            Status = "Valor inválido. Informe o valor no formato 25,00.";
            return;
        }
        _busy = true;
        try
        {
            PixResult result = await _banking.SendPixAsync(new PixRequest(Recipient, amount));
            Status = result.Succeeded
                ? $"Pix de {amount.ToString("C", Br)} SIMULADO. Nenhum dinheiro foi enviado."
                : result.Error ?? "Simulação indisponível.";
        }
        catch (Exception)
        {
            Status = "Falha na simulação.";
        }
        finally { _busy = false; }
        await RefreshAsync();
    }
}
