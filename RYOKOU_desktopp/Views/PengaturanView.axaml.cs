using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;

namespace RYOKOU_desktopp.Views
{
    public partial class PengaturanView : UserControl
    {
        public PengaturanView() => InitializeComponent();

        private void SwitchToNotif_Click(object? sender, RoutedEventArgs e)
        {
            PanelNotifikasi.IsVisible = true;
            PanelPembayaran.IsVisible = false;

            TabNotifBtn.BorderThickness = new Thickness(0, 0, 0, 3);
            TabNotifBtn.Foreground = Brushes.Black;
            TabNotifBtn.FontWeight = FontWeight.Bold;

            TabBayarBtn.BorderThickness = new Thickness(0);
            TabBayarBtn.Foreground = Brushes.Gray;
            TabBayarBtn.FontWeight = FontWeight.Normal;
        }

        private void SwitchToBayar_Click(object? sender, RoutedEventArgs e)
        {
            PanelNotifikasi.IsVisible = false;
            PanelPembayaran.IsVisible = true;

            TabBayarBtn.BorderThickness = new Thickness(0, 0, 0, 3);
            TabBayarBtn.BorderBrush = SolidColorBrush.Parse("#0C3B40");
            TabBayarBtn.Foreground = Brushes.Black;
            TabBayarBtn.FontWeight = FontWeight.Bold;

            TabNotifBtn.BorderThickness = new Thickness(0);
            TabNotifBtn.Foreground = Brushes.Gray;
            TabNotifBtn.FontWeight = FontWeight.Normal;
        }
    }
}