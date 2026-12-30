using System.Windows;

namespace HangRuiTube.Views;

public partial class PasswordDialog : Window
{
    public const string DefaultPassword = "1234";

    public PasswordDialog()
    {
        InitializeComponent();
        Loaded += (_, _) => PwdBox.Focus();
    }

    public string EnteredPassword => PwdBox.Password;

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = PwdBox.Password == DefaultPassword;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
