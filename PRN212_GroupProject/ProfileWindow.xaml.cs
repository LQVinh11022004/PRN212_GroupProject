using Repository.Entities;
using Service;
using System;
using System.Windows;

namespace PRN212_GroupProject
{
    public partial class ProfileWindow : Window
    {
        private readonly MemberService _memberService = new();
        private User _currentUser;

        public ProfileWindow()
        {
            InitializeComponent();
            LoadUserProfile();
        }

        private void LoadUserProfile()
        {
            try
            {
                _currentUser = CurrentUser.Instance;
                if (_currentUser == null)
                {
                    MessageBox.Show("Vui long dang nhap!", "Loi", MessageBoxButton.OK, MessageBoxImage.Warning);
                    this.Close();
                    return;
                }

                // Reload user from database to avoid tracking issues
                _currentUser = _memberService.GetProfile(_currentUser.UserId);

                // Load user info
                txtUserName.Text = _currentUser.FullName;
                txtUserRole.Text = _currentUser.Role;
                txtFullName.Text = _currentUser.FullName;
                txtEmail.Text = _currentUser.Email;
                txtPhone.Text = _currentUser.Phone;

                // Load stats
                var stats = _memberService.GetMemberStats(_currentUser.UserId);
                txtStatPosts.Text = $"{stats.TotalPosts} tin";
                txtStatTrans.Text = $"{stats.TotalBought + stats.TotalSold} giao dich";
                txtStatBought.Text = stats.TotalBought.ToString();
                txtStatRating.Text = $"{stats.AverageRating:F1} ⭐";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Loi: {ex.Message}", "Loi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Vui long nhap ho ten!", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    MessageBox.Show("Vui long nhap so dien thoai!", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Check if changing password
                bool changePassword = !string.IsNullOrEmpty(txtOldPassword.Password);

                if (changePassword)
                {
                    if (txtOldPassword.Password != _currentUser.Password)
                    {
                        MessageBox.Show("Mat khau cu khong dung!", "Loi", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txtNewPassword.Password))
                    {
                        MessageBox.Show("Vui long nhap mat khau moi!", "Thong bao", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    if (txtNewPassword.Password != txtConfirmPassword.Password)
                    {
                        MessageBox.Show("Mat khau xac nhan khong khop!", "Loi", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    if (txtNewPassword.Password.Length < 6)
                    {
                        MessageBox.Show("Mat khau phai co it nhat 6 ky tu!", "Loi", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    _currentUser.Password = txtNewPassword.Password;
                }

                // Update user info
                _currentUser.FullName = txtFullName.Text.Trim();
                _currentUser.Phone = txtPhone.Text.Trim();

                _memberService.UpdateProfile(_currentUser);

                // Update CurrentUser instance
                CurrentUser.Instance = _currentUser;

                MessageBox.Show("Cap nhat ho so thanh cong!", "Thanh cong",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                // Clear password fields
                txtOldPassword.Clear();
                txtNewPassword.Clear();
                txtConfirmPassword.Clear();

                this.DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Loi: {ex.Message}\n\nChi tiet: {ex.InnerException?.Message}", "Loi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}