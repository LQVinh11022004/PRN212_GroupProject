using Repository.Entities;
using Service;
using System;
using System.Windows;
using System.Windows.Controls;

namespace PRN212_GroupProject
{
    public partial class EditPostWindow : Window
    {
        private readonly MemberService _memberService = new();
        private Post _post;

        public EditPostWindow(Post post)
        {
            InitializeComponent();
            _post = post;
            LoadPostData();
        }

        private void LoadPostData()
        {
            try
            {
                txtTitle.Text = _post.Title;
                txtPrice.Text = _post.Price.ToString();
                txtDescription.Text = _post.Description;

                // Set item type
                cboItemType.SelectedIndex = _post.ItemType == "Xe" ? 0 : 1;

                // Set status
                switch (_post.Status)
                {
                    case "Dang ban":
                        cboStatus.SelectedIndex = 0;
                        break;
                    case "Da ban":
                        cboStatus.SelectedIndex = 1;
                        break;
                    case "An":
                        cboStatus.SelectedIndex = 2;
                        break;
                    default:
                        cboStatus.SelectedIndex = 0;
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Loi tai du lieu: {ex.Message}", "Loi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Vui long nhap tieu de!", "Thong bao",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPrice.Text) || !decimal.TryParse(txtPrice.Text, out decimal price))
                {
                    MessageBox.Show("Vui long nhap gia hop le!", "Thong bao",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (price <= 0)
                {
                    MessageBox.Show("Gia phai lon hon 0!", "Thong bao",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Update post
                _post.Title = txtTitle.Text.Trim();
                _post.Price = price;
                _post.Description = txtDescription.Text.Trim();
                _post.Status = (cboStatus.SelectedItem as ComboBoxItem)?.Content.ToString();

                _memberService.UpdatePost(_post);

                MessageBox.Show("Cap nhat tin dang thanh cong!", "Thanh cong",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Loi: {ex.Message}", "Loi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Ban co chac muon huy thay doi?", "Xac nhan",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                this.DialogResult = false;
                this.Close();
            }
        }
    }
}