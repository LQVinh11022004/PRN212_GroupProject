using Repository.Entities;
using Service;
using System;
using System.Windows;
using System.Windows.Controls;

namespace PRN212_GroupProject
{
    public partial class CreateReviewWindow : Window
    {
        private readonly MemberService _memberService = new();
        private readonly AccountService _accountService = new();
        private Transaction _transaction;
        private int _toUserId;

        public CreateReviewWindow(Transaction transaction)
        {
            InitializeComponent();
            _transaction = transaction;
            LoadTransactionInfo();
        }

        private void LoadTransactionInfo()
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

                // Xac dinh nguoi nhan danh gia
                if (_transaction.BuyerId == currentUser.UserId)
                {
                    // Current user la nguoi mua -> danh gia nguoi ban
                    _toUserId = _transaction.SellerId;

                    // Load seller info from Service
                    var seller = _accountService.GetUserById(_toUserId);
                    txtToUser.Text = $"Danh gia nguoi ban: {seller?.FullName ?? "Unknown"}";
                }
                else
                {
                    // Current user la nguoi ban -> danh gia nguoi mua
                    _toUserId = _transaction.BuyerId;

                    // Load buyer info from Service
                    var buyer = _accountService.GetUserById(_toUserId);
                    txtToUser.Text = $"Danh gia nguoi mua: {buyer?.FullName ?? "Unknown"}";
                }

                // Default 5 stars
                cboRating.SelectedIndex = 4;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Loi: {ex.Message}", "Loi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Rating_Changed(object sender, SelectionChangedEventArgs e)
        {
            // Optional: Show rating preview or animation
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cboRating.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui long chon so sao!", "Thong bao",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var currentUser = CurrentUser.Instance;
                if (currentUser == null)
                {
                    MessageBox.Show("Vui long dang nhap!", "Loi", MessageBoxButton.OK, MessageBoxImage.Warning);
                    this.Close();
                    return;
                }

                // Get rating (1-5 stars)
                var rating = cboRating.SelectedIndex + 1;
                var comment = txtComment.Text.Trim();

                // Validation
                if (string.IsNullOrEmpty(comment))
                {
                    var result = MessageBox.Show(
                        "Ban chua nhap nhan xet. Ban co muon tiep tuc?",
                        "Xac nhan",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.No)
                    {
                        return;
                    }
                }

                // Create review
                _memberService.CreateReview(
                    _transaction.TransId,
                    currentUser.UserId,
                    _toUserId,
                    rating,
                    comment
                );

                MessageBox.Show(
                    $"Da gui danh gia {rating} sao!\n\nCam on ban da danh gia!",
                    "Thanh cong",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Loi: {ex.Message}\n\nChi tiet: {ex.InnerException?.Message}", "Loi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show(
                "Ban co chac muon huy danh gia?",
                "Xac nhan",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.DialogResult = false;
                this.Close();
            }
        }
    }
}