using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using RYOKOU_desktopp.Views;

namespace RYOKOU_desktopp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        PageContent.Content = new DashboardView();
    }

    private void OnLoginSuccess(object? sender, System.EventArgs e)
    {
        LoginScreen.IsVisible = false;
        AdminLayout.IsVisible = true;
        SetActiveMenu(BtnDashboard, new DashboardView());
    }

    private void Logout_Click(object? sender, RoutedEventArgs e)
    {
        AdminLayout.IsVisible = false;
        LoginScreen.IsVisible = true;
    }

    private void NavDashboard_Click(object? sender, RoutedEventArgs e) => SetActiveMenu(BtnDashboard, new DashboardView());
    private void NavDataMotor_Click(object? sender, RoutedEventArgs e) => SetActiveMenu(BtnDataMotor, new DataMotorView());
    private void NavTransaksi_Click(object? sender, RoutedEventArgs e) => SetActiveMenu(BtnTransaksi, new KelolaTransaksiView());
    private void NavPengaturan_Click(object? sender, RoutedEventArgs e) => SetActiveMenu(BtnPengaturan, new PengaturanView());

    private void SetActiveMenu(Button activeBtn, UserControl view)
    {
        Button[] menus = { BtnDashboard, BtnDataMotor, BtnTransaksi, BtnPengaturan };
        foreach (var btn in menus)
        {
            btn.Background = Brushes.Transparent;
            btn.Foreground = Brushes.White;
            btn.FontWeight = FontWeight.Normal;
        }

        activeBtn.Background = Brushes.White;
        activeBtn.Foreground = SolidColorBrush.Parse("#0C3B40");
        activeBtn.FontWeight = FontWeight.Bold;

        PageContent.Content = view;
    }
}