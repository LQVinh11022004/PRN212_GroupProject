using Repository.Entities;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PRN212_GroupProject
{
    public partial class TransactionHistoryWindow : Window
    {
        private readonly MemberService _memberService = new();
        private List<Transaction> _allTransactions;
        private int _currentUserId;

        public TransactionHistoryWindow()
        {
            InitializeComponent();
            LoadTransactions();
        }

        private void LoadTransactions()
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

                _currentUserId = currentUser.UserId;
                _allTransactions = _memberService.GetMyTransactions(_currentUserId);
                dgTransactions.ItemsSource = _allTransactions;
                UpdateStats(_allTransactions);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Loi: {ex.Message}", "Loi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateStats(List<Transaction> transactions)
        {
            txtTotalTrans.Text = transactions.Count.ToString();
            txtCompleted.Text = transactions.Count(t => t.Status == "Hoan tat").ToString();
            txtProcessing.Text = transactions.Count(t => t.Status == "Dang xu ly").ToString();
        }

        private void RoleFilter_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (_allTransactions == null) return;

            var selected = (cboRoleFilter.SelectedItem as ComboBoxItem)?.Content.ToString();

            var filtered = selected switch
            {
                "Toi la nguoi mua" => _allTransactions.Where(t => t.BuyerId == _currentUserId).ToList(),
                "Toi la nguoi ban" => _allTransactions.Where(t => t.SellerId == _currentUserId).ToList(),
                _ => _allTransactions
            };

            dgTransactions.ItemsSource = filtered;
            UpdateStats(filtered);
        }

        private void ViewDetail_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is Transaction trans)
            {
                var role = trans.BuyerId == _currentUserId ? "Nguoi mua" : "Nguoi ban";
                var counterParty = trans.BuyerId == _currentUserId ? trans.Seller : trans.Buyer;

                var detail = $"=== CHI TIET GIAO DICH ===\n\n" +
                    $"Ma giao dich: {trans.TransId}\n" +
                    $"Tin dang: {trans.Post?.Title}\n" +
                    $"Vai tro cua ban: {role}\n" +
                    $"Doi tac: {counterParty?.FullName}\n" +
                    $"SDT doi tac: {counterParty?.Phone}\n" +
                    $"Email doi tac: {counterParty?.Email}\n" +
                    $"Gia: {trans.FinalPrice:N0} VND\n" +
                    $"Trang thai: {trans.Status}\n" +
                    $"Ngay tao: {trans.CreatedAt:dd/MM/yyyy HH:mm}";

                MessageBox.Show(detail, "Chi tiet giao dich", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Review_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button?.Tag is Transaction trans)
            {
                if (trans.Status != "Hoan tat")
                {
                    MessageBox.Show("Chi co the danh gia giao dich da hoan tat!", "Thong bao",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var window = new CreateReviewWindow(trans);
                window.ShowDialog();
            }
        }
    }
}