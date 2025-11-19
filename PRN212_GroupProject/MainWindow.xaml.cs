using Service;
using System.Windows;

namespace PRN212_GroupProject
{
    public partial class MainWindow : Window
    {
        private readonly MemberService _memberService = new();

        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;

            // Kiem tra login
            if (!CurrentUser.IsLoggedIn)
            {
                MessageBox.Show("Ban can dang nhap!", "Chua dang nhap",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                new LoginWindow().Show();
                this.Close();
                return;
            }

            LoadUserData();
        }

        private void LoadUserData()
        {
            try
            {
                var currentUser = CurrentUser.Instance;
                if (currentUser == null) return;

                // Load statistics
                var stats = _memberService.GetMemberStats(currentUser.UserId);
                txtTotalPosts.Text = stats.TotalPosts.ToString();
                txtActivePosts.Text = $"Dang ban: {stats.ActivePosts}";
                txtTotalBought.Text = stats.TotalBought.ToString();
                txtTotalSold.Text = stats.TotalSold.ToString();
                txtAvgRating.Text = stats.AverageRating.ToString("F1");
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Loi tai du lieu: {ex.Message}", "Loi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreatePost_Click(object sender, RoutedEventArgs e)
        {
            var window = new CreatePostWindow();
            window.ShowDialog();
            LoadUserData(); // Refresh stats
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            var window = new SearchWindow();
            window.ShowDialog();
        }

        private void MyPosts_Click(object sender, RoutedEventArgs e)
        {
            var window = new MyPostsWindow();
            window.ShowDialog();
            LoadUserData(); // Refresh stats
        }

        private void Transactions_Click(object sender, RoutedEventArgs e)
        {
            var window = new TransactionHistoryWindow();
            window.ShowDialog();
        }

        private void Reviews_Click(object sender, RoutedEventArgs e)
        {
            var window = new ReviewsWindow();
            window.ShowDialog();
        }

        private void Help_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Huong dan su dung:\n\n" +
                "1. Dang tin ban: Tao tin dang ban xe/pin\n" +
                "2. Tim kiem: Tim xe/pin phu hop\n" +
                "3. Tin cua toi: Quan ly tin dang\n" +
                "4. Lich su giao dich: Xem giao dich\n" +
                "5. Danh gia: Xem danh gia\n\n" +
                "Lien he ho tro: support@evmarket.com",
                "Ho tro",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void OpenProfile_Click(object sender, RoutedEventArgs e)
        {
            var window = new ProfileWindow();
            window.ShowDialog();
            LoadUserData(); // Refresh if profile updated
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.Instance = null;
            MessageBox.Show("Da dang xuat!", "Thong bao",
                MessageBoxButton.OK, MessageBoxImage.Information);
            new LoginWindow().Show();
            this.Close();
        }
    }
}