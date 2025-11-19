using Repository.Entities;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace PRN212_GroupProject
{
    public partial class SearchWindow : Window
    {
        private readonly MemberService _memberService = new();
        private List<Post> _searchResults;
        private List<Post> _allResults;

        public SearchWindow()
        {
            InitializeComponent();
            LoadAllPosts();
        }

        private void LoadAllPosts()
        {
            try
            {
                _allResults = _memberService.SearchPosts("", "Tat ca", null, null, "Dang ban");
                _searchResults = _allResults;
                UpdateResults();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Loi: {ex.Message}", "Loi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            PerformSearch();
        }

        private void Keyword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                PerformSearch();
            }
        }

        private void PerformSearch()
        {
            try
            {
                var keyword = txtKeyword.Text.Trim();
                var itemType = (cboItemType.SelectedItem as ComboBoxItem)?.Content.ToString();
                var status = (cboStatus.SelectedItem as ComboBoxItem)?.Content.ToString();

                decimal? minPrice = null;
                if (!string.IsNullOrWhiteSpace(txtMinPrice.Text) && decimal.TryParse(txtMinPrice.Text, out decimal min))
                {
                    minPrice = min;
                }

                decimal? maxPrice = null;
                if (!string.IsNullOrWhiteSpace(txtMaxPrice.Text) && decimal.TryParse(txtMaxPrice.Text, out decimal max))
                {
                    maxPrice = max;
                }

                // Validate price range
                if (minPrice.HasValue && maxPrice.HasValue && minPrice > maxPrice)
                {
                    MessageBox.Show("Gia tu phai nho hon gia den!", "Loi",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                _allResults = _memberService.SearchPosts(keyword, itemType, minPrice, maxPrice, status);
                _searchResults = _allResults;

                // Apply current sort
                ApplySort();

                UpdateResults();

                if (_searchResults.Count == 0)
                {
                    ShowEmptyState();
                }
                else
                {
                    HideEmptyState();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Loi: {ex.Message}", "Loi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            txtKeyword.Clear();
            txtMinPrice.Clear();
            txtMaxPrice.Clear();
            cboItemType.SelectedIndex = 0;
            cboStatus.SelectedIndex = 0;
            cboSort.SelectedIndex = 0;

            LoadAllPosts();
            HideEmptyState();
        }

        private void Sort_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (_searchResults == null) return;
            ApplySort();
            UpdateResults();
        }

        private void ApplySort()
        {
            if (_searchResults == null || cboSort == null) return;

            var selected = (cboSort.SelectedItem as ComboBoxItem)?.Content.ToString();

            _searchResults = selected switch
            {
                "Gia thap den cao" => _searchResults.OrderBy(p => p.Price).ToList(),
                "Gia cao den thap" => _searchResults.OrderByDescending(p => p.Price).ToList(),
                _ => _searchResults.OrderByDescending(p => p.CreatedAt).ToList()
            };
        }

        private void UpdateResults()
        {
            dgResults.ItemsSource = _searchResults;

            if (txtResultCount != null)
            {
                txtResultCount.Text = _searchResults?.Count > 0
                    ? $"{_searchResults.Count} tin dang"
                    : "0 tin dang";
            }
        }

        private void ShowEmptyState()
        {
            if (dgResults != null) dgResults.Visibility = Visibility.Collapsed;
            if (pnlEmptyState != null) pnlEmptyState.Visibility = Visibility.Visible;
        }

        private void HideEmptyState()
        {
            if (dgResults != null) dgResults.Visibility = Visibility.Visible;
            if (pnlEmptyState != null) pnlEmptyState.Visibility = Visibility.Collapsed;
        }

        private void ViewDetail_Click(object sender, MouseButtonEventArgs e)
        {
            if (dgResults.SelectedItem is Post post)
            {
                ShowPostDetail(post);
            }
        }

        private void ViewDetail_Button_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is Post post)
            {
                ShowPostDetail(post);
            }
        }

        private void ShowPostDetail(Post post)
        {
            var detail = $"════════════════════════════════\n" +
                $"         CHI TIET TIN DANG\n" +
                $"════════════════════════════════\n\n" +
                $"📋 Tieu de:\n   {post.Title}\n\n" +
                $"💰 Gia:\n   {post.Price:N0} VND\n\n" +
                $"📦 Loai:\n   {post.ItemType}\n\n" +
                $"📊 Trang thai:\n   {post.Status}\n\n" +
                $"👤 Nguoi ban:\n   {post.User?.FullName}\n" +
                $"   📞 SDT: {post.User?.Phone}\n" +
                $"   📧 Email: {post.User?.Email}\n\n" +
                $"📅 Ngay dang:\n   {post.CreatedAt:dd/MM/yyyy HH:mm}\n\n" +
                $"📝 Mo ta:\n{post.Description}\n\n" +
                $"════════════════════════════════";

            MessageBox.Show(detail, "Chi tiet tin dang", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Buy_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is Post post)
            {
                var currentUser = CurrentUser.Instance;
                if (currentUser == null)
                {
                    MessageBox.Show("Vui long dang nhap de mua hang!", "Chua dang nhap",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (post.UserId == currentUser.UserId)
                {
                    MessageBox.Show("Ban khong the mua tin cua chinh minh!", "Khong hop le",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (post.Status != "Dang ban")
                {
                    MessageBox.Show("Tin dang nay khong con ban!", "Khong kha dung",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    $"════════════════════════════════\n" +
                    $"       XAC NHAN MUA HANG\n" +
                    $"════════════════════════════════\n\n" +
                    $"📋 {post.Title}\n\n" +
                    $"💰 Gia: {post.Price:N0} VND\n\n" +
                    $"👤 Nguoi ban: {post.User?.FullName}\n" +
                    $"📞 SDT: {post.User?.Phone}\n\n" +
                    $"Ban co chac chan muon mua?\n\n" +
                    $"════════════════════════════════",
                    "Xac nhan mua hang",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        // Create transaction
                        var transaction = _memberService.BuyPost(post.PostId, currentUser.UserId, post.UserId, post.Price);

                        // Create payment
                        var payment = _memberService.CreatePayment(transaction.TransId, post.Price, "Chuyen khoan ngan hang");

                        MessageBox.Show(
                            $"════════════════════════════════\n" +
                            $"     TAO GIAO DICH THANH CONG!\n" +
                            $"════════════════════════════════\n\n" +
                            $"✅ Ma giao dich: #{transaction.TransId}\n" +
                            $"💳 Ma thanh toan: #{payment.PaymentId}\n" +
                            $"💰 So tien: {post.Price:N0} VND\n\n" +
                            $"📞 Lien he nguoi ban:\n" +
                            $"   Ten: {post.User?.FullName}\n" +
                            $"   SDT: {post.User?.Phone}\n" +
                            $"   Email: {post.User?.Email}\n\n" +
                            $"Vui long chuyen khoan va lien he nguoi ban!\n\n" +
                            $"════════════════════════════════",
                            "Thanh cong",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        // Refresh search results
                        PerformSearch();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Loi khi tao giao dich:\n\n{ex.Message}", "Loi",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}