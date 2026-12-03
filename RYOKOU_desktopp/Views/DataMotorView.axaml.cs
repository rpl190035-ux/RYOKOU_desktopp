using Avalonia.Controls;
using Avalonia.Interactivity;

namespace RYOKOU_desktopp.Views
{
    public partial class DataMotorView : UserControl
    {
        public DataMotorView() => InitializeComponent();

        private void ShowModal_Click(object? sender, RoutedEventArgs e) => AddMotorModal.IsVisible = true;
        private void HideModal_Click(object? sender, RoutedEventArgs e) => AddMotorModal.IsVisible = false;
    }
}