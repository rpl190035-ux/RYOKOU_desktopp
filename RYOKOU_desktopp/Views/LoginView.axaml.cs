using Avalonia.Controls;
using Avalonia.Interactivity;

namespace RYOKOU_desktopp.Views;

public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();
    }

    private void ShowPassword_Checked(object? sender, RoutedEventArgs e)
    {
        var checkBox = sender as CheckBox;
        if (TxtPassword != null)
        {
            TxtPassword.PasswordChar = (checkBox?.IsChecked == true) ? '\0' : '*';
        }
    }

    private void LoginBtn_Click(object? sender, RoutedEventArgs e)
    {
        if (this.VisualRoot is MainWindow mainWindow)
        {
            mainWindow.MasukKeDashboard();
        }
    }
}