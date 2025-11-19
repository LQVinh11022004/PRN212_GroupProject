using Repository.Entities;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PRN212_GroupProject
{
    public partial class Dashboard : Window
    {
        private readonly AdminService _adminService = new();
        private List<User> _allUsers;
        private List<Post> _allPosts;

        public Dashboard()
        {
            InitializeComponent();
            LoadData();
            LoadAdminName();
        }

        private void LoadAdminName()
        {
            try
            {
                var current = CurrentUser.Instance;
                lblAdminName.Text = $"Xin chào, {current?.FullName ?? "Admin"}";
            }
            catch { }
        }

        private void LoadData()
        {
            try
            {
                // Load Users
                _allUsers = _adminService.GetAllUsers();
                dgUsers.ItemsSource = _allUsers;

                // Load Posts
                _allPosts = _adminService.GetAllPosts();
                dgPosts.ItemsSource = _allPosts;

                // Load Transactions
                var transactions = _adminService.GetAllTransactions();
                dgTransactions.ItemsSource = transactions;

                // Load Payments
                var payments = _adminService.GetAllPayments();
                dgPayments.ItemsSource = payments;

                // Update Statistics
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu:\n{ex.Message}",
                    "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                var stats = _adminService.GetStatistics();

                // Users
                txtStatUsers.Text = stats.TotalUsers.ToString();
                txtStatAdmins.Text = stats.TotalAdmins.ToString();
                txtStatMembers.Text = stats.TotalMembers.ToString();
                txtStatLocked.Text = stats.LockedUsers.ToString();

                // Posts
                txtStatPosts.Text = stats.TotalPosts.ToString();
                txtStatActivePosts.Text = stats.ActivePosts.ToString();
                txtStatSoldPosts.Text = stats.SoldPosts.ToString();

                // Transactions
                txtStatTransactions.Text = stats.TotalTransactions.ToString();
                txtStatCompleted.Text = stats.CompletedTransactions.ToString();
                txtStatProcessing.Text = stats.ProcessingTransactions.ToString();

                // Revenue - FIX HERE
                txtStatRevenue.Text = $"{stats.TotalRevenue:N0} ₫";
                txtStatPaid.Text = stats.PaidPayments.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi cập nhật thống kê: {ex.Message}", "Lỗi");
            }
        }

        #region User Management

        private void UserFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (_allUsers == null) return;

            var selected = (cboUserFilter.SelectedItem as ComboBoxItem)?.Content.ToString();

            var filtered = selected switch
            {
                "Admin" => _allUsers.Where(u => u.Role == "Admin").ToList(),
                "Member" => _allUsers.Where(u => u.Role == "Member").ToList(),
                "Locked" => _allUsers.Where(u => u.Role == "Locked").ToList(),
                _ => _allUsers
            };

            dgUsers.ItemsSource = filtered;
        }

        private void SetAdmin_Click(object sender, RoutedEventArgs e)
        {
            var user = (User)((Button)sender).DataContext;
            if (MessageBox.Show($"Đặt {user.FullName} làm Admin?", "Xác nhận",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    _adminService.UpdateUserRole(user.UserId, "Admin");
                    LoadData();
                    MessageBox.Show("Đã cập nhật vai trò!", "Thành công",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SetMember_Click(object sender, RoutedEventArgs e)
        {
            var user = (User)((Button)sender).DataContext;
            if (MessageBox.Show($"Đặt {user.FullName} làm Member?", "Xác nhận",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    _adminService.UpdateUserRole(user.UserId, "Member");
                    LoadData();
                    MessageBox.Show("Đã cập nhật vai trò!", "Thành công",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void LockUser_Click(object sender, RoutedEventArgs e)
        {
            var user = (User)((Button)sender).DataContext;
            if (MessageBox.Show($"Khóa tài khoản {user.FullName}?\n\nRole sẽ chuyển thành 'Locked'",
                "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    _adminService.LockUser(user.UserId);
                    LoadData();
                    MessageBox.Show("Đã khóa tài khoản!", "Thành công",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        #endregion

        #region Post Management

        private void PostFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (_allPosts == null) return;

            var selected = (cboPostFilter.SelectedItem as ComboBoxItem)?.Content.ToString();

            var filtered = selected switch
            {
                "Đang bán" => _allPosts.Where(p => p.Status == "Dang ban").ToList(),
                "Đã bán" => _allPosts.Where(p => p.Status == "Da ban").ToList(),
                "Ẩn" => _allPosts.Where(p => p.Status == "An").ToList(),
                _ => _allPosts
            };

            dgPosts.ItemsSource = filtered;
        }

        private void HidePost_Click(object sender, RoutedEventArgs e)
        {
            var post = (Post)((Button)sender).DataContext;
            if (MessageBox.Show($"Ẩn tin: \"{post.Title}\"?", "Xác nhận",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    _adminService.UpdatePostStatus(post.PostId, "An");
                    LoadData();
                    MessageBox.Show("Đã ẩn tin đăng!", "Thành công",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ShowPost_Click(object sender, RoutedEventArgs e)
        {
            var post = (Post)((Button)sender).DataContext;
            if (MessageBox.Show($"Mở lại tin: \"{post.Title}\"?", "Xác nhận",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    _adminService.UpdatePostStatus(post.PostId, "Dang ban");
                    LoadData();
                    MessageBox.Show("Đã mở lại tin đăng!", "Thành công",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeletePost_Click(object sender, RoutedEventArgs e)
        {
            var post = (Post)((Button)sender).DataContext;
            if (MessageBox.Show($"XÓA VĨNH VIỄN tin: \"{post.Title}\"?\n\nHành động này không thể hoàn tác!",
                "Cảnh báo", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                try
                {
                    _adminService.DeletePost(post.PostId);
                    LoadData();
                    MessageBox.Show("Đã xóa tin đăng!", "Thành công",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        #endregion

        private void RefreshData_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
            MessageBox.Show("Đã làm mới dữ liệu!", "Thông báo",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất?",
                "Xác nhận đăng xuất",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                CurrentUser.Instance = null;

                var loginWindow = new LoginWindow();
                loginWindow.Show();

                this.Close();
            }
        }
    }
}