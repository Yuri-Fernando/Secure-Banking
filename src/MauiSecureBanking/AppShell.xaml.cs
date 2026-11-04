using MauiSecureBanking.Views;

namespace MauiSecureBanking;

public partial class AppShell : Shell
{
    public AppShell(DashboardPage dashboard)
    {
        InitializeComponent();
        var content = new ShellContent { Title = "Visão geral", Route = "dashboard", Content = dashboard };
        Shell.SetTabBarIsVisible(content, false);
        var tab = new Tab { Title = "Conta" };
        tab.Items.Add(content);
        var tabs = new TabBar();
        tabs.Items.Add(tab);
        Items.Add(tabs);
    }
}
