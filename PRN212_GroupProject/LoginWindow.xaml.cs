using Service;
using System.Windows;

namespace PRN212_GroupProject
{
    public partial class LoginWindow : Window
    {
        private AccountService _service;

        public LoginWindow()
        {
            InitializeComponent();
            _service = new AccountService();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui long nhap day du!", "Thieu thong tin",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var account = _service.Authenticate(email, password);

            if (account != null)
            {
                // Check if locked
                if (account.Role == "Locked")
                {
                    MessageBox.Show("Tai khoan cua ban da bi khoa!", "Loi",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                CurrentUser.Instance = account;
                MessageBox.Show($"Chao mung {account.FullName}!", "Dang nhap thanh cong",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                if (account.Role == "Admin")
                {
                    new Dashboard().Show();
                }
                else
                {
                    new MainWindow().Show();
                }

                this.Close();
            }
            else
            {
                MessageBox.Show("Email hoac mat khau sai!", "Dang nhap that bai",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}