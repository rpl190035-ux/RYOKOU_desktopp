using System;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace RYOKOU_desktopp.Views
{
    public partial class LoginView : UserControl
    {
        public event EventHandler? LoginSuccess;

        public LoginView() => InitializeComponent();

        private void ShowPass_Changed(object? sender, RoutedEventArgs e)
        {
            if (sender is CheckBox cb)
                TxtPassword.PasswordChar = cb.IsChecked == true ? '\0' : '•';
        }

        private void LoginBtn_Click(object? sender, RoutedEventArgs e)
        {
            LoginSuccess?.Invoke(this, EventArgs.Empty);
        }
    }
}