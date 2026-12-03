using Avalonia.Controls;
using Avalonia.Interactivity;

namespace RYOKOU_desktopp.Views
{
    public partial class KelolaTransaksiView : UserControl
    {
        public KelolaTransaksiView() => InitializeComponent();

        private void OpenVerifyModal_Click(object? sender, RoutedEventArgs e) => VerifyModal.IsVisible = true;
        private void CloseVerifyModal_Click(object? sender, RoutedEventArgs e) => VerifyModal.IsVisible = false;
    }
}