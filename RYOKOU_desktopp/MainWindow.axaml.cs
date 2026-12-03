using Avalonia.Controls;
using Avalonia.Interactivity;
using RYOKOU_desktopp.Views;

namespace RYOKOU_desktopp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        // Set halaman default pertama saat masuk dashboard adalah DashboardView
        PageContent.Content = new DashboardView();
    }

    // Fungsi yang dipanggil dari LoginView saat tombol Login diklik
    public void MasukKeDashboard()
    {
        LoginScreen.IsVisible = false;
        AdminLayout.IsVisible = true;

        // Pastikan konten default termuat
        PageContent.Content = new DashboardView();
    }

    // Tombol Keluar (Logout)
    private void Logout_Click(object? sender, RoutedEventArgs e)
    {
        AdminLayout.IsVisible = false;
        LoginScreen.IsVisible = true;
    }

    // Navigasi Menu Sidebar
    private void NavDashboard_Click(object? sender, RoutedEventArgs e)
    {
        PageContent.Content = new DashboardView();
    }

    private void NavDataMotor_Click(object? sender, RoutedEventArgs e)
    {
        PageContent.Content = new DataMotorView();
    }

    private void NavTransaksi_Click(object? sender, RoutedEventArgs e)
    {
        PageContent.Content = new KelolaTransaksiView();
    }

    private void NavPengaturan_Click(object? sender, RoutedEventArgs e)
    {
        // Tambahkan view pengaturan Anda di sini jika sudah ada
        // PageContent.Content = new PengaturanView();
    }
}