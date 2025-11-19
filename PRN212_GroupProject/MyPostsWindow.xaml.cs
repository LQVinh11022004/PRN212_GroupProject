using Repository.Entities;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PRN212_GroupProject
{
    public partial class MyPostsWindow : Window
    {
        private readonly MemberService _memberService = new();
        private List<Post> _allPosts;

        public MyPostsWindow()
        {
            InitializeComponent();
            LoadMyPosts();
        }

        private void LoadMyPosts()
        {
            try
            {
                var currentUser = CurrentUser.Instance;
                if (currentUser == null)
                {
                    MessageBox.Show("Vui long dang nhap!", "Loi", MessageBoxButton.OK, MessageBoxImage.Warning);
                    this.Close();
                    return;
                }

                _allPosts = _memberService.GetMyPosts(currentUser.UserId);
                dgMyPosts.ItemsSource = _allPosts;
                txtTotalCount.Text = $"{_allPosts.Count} tin";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Loi: {ex.Message}", "Loi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void StatusFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (_allPosts == null) return;

            var selected = (cboStatusFilter.SelectedItem as ComboBoxItem)?.Content.ToString();

            var filtered = selected switch
            {
                "Dang ban" => _allPosts.Where(p => p.Status == "Dang ban").ToList(),
                "Da ban" => _allPosts.Where(p => p.Status == "Da ban").ToList(),
                "An" => _allPosts.Where(p => p.Status == "An").ToList(),
                _ => _allPosts
            };

            dgMyPosts.ItemsSource = filtered;
            txtTotalCount.Text = $"{filtered.Count} tin";
        }

        private void CreateNew_Click(object sender, RoutedEventArgs e)
        {
            var window = new CreatePostWindow();
            if (window.ShowDialog() == true)
            {
                LoadMyPosts();
            }
        }

        private void View_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is Post post)
            {
                var detail = $"=== CHI TIET TIN DANG ===\n\n" +
                    $"ID: {post.PostId}\n" +
                    $"Tieu de: {post.Title}\n" +
                    $"Gia: {post.Price:N0} VND\n" +
                    $"Loai: {post.ItemType}\n" +
                    $"Trang thai: {post.Status}\n" +
                    $"Ngay dang: {post.CreatedAt:dd/MM/yyyy HH:mm}\n\n" +
                    $"Mo ta:\n{post.Description}";

                MessageBox.Show(detail, "Chi tiet tin dang", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is Post post)
            {
                var window = new EditPostWindow(post);
                if (window.ShowDialog() == true)
                {
                    LoadMyPosts();
                }
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is Post post)
            {
                var result = MessageBox.Show(
                    $"Xoa tin dang: \"{post.Title}\"?\n\nHanh dong nay khong the hoan tac!",
                    "Xac nhan xoa",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _memberService.DeletePost(post.PostId);
                        MessageBox.Show("Da xoa tin dang!", "Thanh cong",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadMyPosts();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Loi: {ex.Message}", "Loi",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}