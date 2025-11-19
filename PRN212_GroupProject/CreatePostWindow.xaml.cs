using Repository.Entities;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PRN212_GroupProject
{
    public partial class CreatePostWindow : Window
    {
        private readonly MemberService _memberService = new();
        private List<string> _imageUrls = new List<string>();
        private const int MAX_IMAGES = 10;
        private const int MAX_DESCRIPTION_LENGTH = 1000;

        public CreatePostWindow()
        {
            InitializeComponent();

            // CRITICAL: Add null check before setting event handlers
            if (txtDescription != null)
            {
                txtDescription.TextChanged += Description_TextChanged;
            }

            UpdateImageCount();

            // Initialize suggested price text
            if (txtSuggestedPrice != null)
            {
                txtSuggestedPrice.Text = "AI goi y: Chua co du lieu";
                txtSuggestedPrice.Foreground = new SolidColorBrush(Colors.Gray);
            }
        }

        private void ItemType_Changed(object sender, SelectionChangedEventArgs e)
        {
            // Add null check
            if (txtSuggestedPrice != null)
            {
                txtSuggestedPrice.Text = "AI goi y: Chua co du lieu";
                txtSuggestedPrice.Foreground = new SolidColorBrush(Colors.Gray);
            }
        }

        private void Description_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtCharCount == null || txtDescription == null) return;

            int length = txtDescription.Text.Length;
            txtCharCount.Text = $"{length} / {MAX_DESCRIPTION_LENGTH} ky tu";

            if (length > MAX_DESCRIPTION_LENGTH)
            {
                txtCharCount.Foreground = new SolidColorBrush(Colors.Red);
                txtDescription.Text = txtDescription.Text.Substring(0, MAX_DESCRIPTION_LENGTH);
                txtDescription.SelectionStart = MAX_DESCRIPTION_LENGTH;
            }
            else if (length > MAX_DESCRIPTION_LENGTH * 0.9)
            {
                txtCharCount.Foreground = new SolidColorBrush(Color.FromRgb(243, 156, 18));
            }
            else
            {
                txtCharCount.Foreground = new SolidColorBrush(Colors.Gray);
            }
        }

        private void GetSuggestion_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selectedItem = cboItemType.SelectedItem as ComboBoxItem;
                var itemTypeText = selectedItem?.Content.ToString();

                // Extract item type (remove emoji)
                var itemType = itemTypeText?.Contains("Xe") == true ? "Xe" : "Pin";

                if (string.IsNullOrEmpty(itemType))
                {
                    MessageBox.Show("Vui long chon loai!", "Thong bao",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var suggestedPrice = _memberService.SuggestPrice(itemType);

                if (txtSuggestedPrice != null)
                {
                    if (suggestedPrice > 0)
                    {
                        txtSuggestedPrice.Text = $"AI goi y: {suggestedPrice:N0} VND";
                        txtSuggestedPrice.Foreground = new SolidColorBrush(Color.FromRgb(52, 152, 219));

                        MessageBox.Show(
                            $"Gia trung binh thi truong cho {itemType}:\n\n" +
                            $"{suggestedPrice:N0} VND\n\n" +
                            "Day chi la gia tham khao tu du lieu giao dich gan day.\n" +
                            "Ban co the dieu chinh tuy theo tinh trang thuc te!",
                            "AI goi y gia",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                    }
                    else
                    {
                        txtSuggestedPrice.Text = "AI goi y: Chua co du lieu";
                        txtSuggestedPrice.Foreground = new SolidColorBrush(Colors.Gray);

                        MessageBox.Show(
                            "Chua co du lieu giao dich cho loai nay!\n\n" +
                            "Hay tham khao gia tren thi truong.",
                            "Thong bao",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Loi: {ex.Message}", "Loi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddImage_Click(object sender, RoutedEventArgs e)
        {
            var url = txtImageUrl.Text.Trim();

            if (string.IsNullOrEmpty(url))
            {
                MessageBox.Show("Vui long nhap URL hinh anh!", "Thong bao",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_imageUrls.Count >= MAX_IMAGES)
            {
                MessageBox.Show($"Chi duoc them toi da {MAX_IMAGES} hinh anh!", "Thong bao",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_imageUrls.Contains(url))
            {
                MessageBox.Show("Hinh anh nay da duoc them!", "Thong bao",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _imageUrls.Add(url);
            UpdateImageList();
            txtImageUrl.Clear();
            txtImageUrl.Focus();
        }

        private void UpdateImageList()
        {
            if (pnlImages == null) return;

            pnlImages.Children.Clear();

            if (_imageUrls.Count == 0)
            {
                var emptyText = new TextBlock
                {
                    Text = "Chua co hinh anh nao",
                    FontSize = 13,
                    Foreground = new SolidColorBrush(Colors.Gray),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(0, 30, 0, 30)
                };
                pnlImages.Children.Add(emptyText);
            }
            else
            {
                for (int i = 0; i < _imageUrls.Count; i++)
                {
                    var imageCard = CreateImageCard(_imageUrls[i], i);
                    pnlImages.Children.Add(imageCard);
                }
            }

            UpdateImageCount();
        }

        private Border CreateImageCard(string url, int index)
        {
            var border = new Border
            {
                Background = new SolidColorBrush(Colors.White),
                BorderBrush = new SolidColorBrush(Color.FromRgb(52, 152, 219)),
                BorderThickness = new Thickness(2),
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(10),
                Margin = new Thickness(0, 0, 0, 8)
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(30) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Index
            var indexText = new TextBlock
            {
                Text = $"#{index + 1}",
                FontSize = 12,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(52, 152, 219)),
                VerticalAlignment = VerticalAlignment.Center
            };
            Grid.SetColumn(indexText, 0);
            grid.Children.Add(indexText);

            // URL
            var urlText = new TextBlock
            {
                Text = url,
                FontSize = 13,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(10, 0, 10, 0)
            };
            Grid.SetColumn(urlText, 1);
            grid.Children.Add(urlText);

            // Delete button
            var deleteBtn = new Button
            {
                Content = "X",
                Width = 35,
                Height = 30,
                Background = new SolidColorBrush(Color.FromRgb(231, 76, 60)),
                Foreground = new SolidColorBrush(Colors.White),
                FontWeight = FontWeights.Bold,
                Cursor = System.Windows.Input.Cursors.Hand,
                Tag = url
            };
            deleteBtn.Click += RemoveImage_Click;
            Grid.SetColumn(deleteBtn, 2);
            grid.Children.Add(deleteBtn);

            border.Child = grid;
            return border;
        }

        private void RemoveImage_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var url = button?.Tag as string;

            if (!string.IsNullOrEmpty(url) && _imageUrls.Contains(url))
            {
                _imageUrls.Remove(url);
                UpdateImageList();
            }
        }

        private void UpdateImageCount()
        {
            if (txtImageCount == null) return;

            txtImageCount.Text = $"{_imageUrls.Count} / {MAX_IMAGES} hinh";

            if (_imageUrls.Count >= MAX_IMAGES)
            {
                txtImageCount.Foreground = new SolidColorBrush(Color.FromRgb(231, 76, 60));
            }
            else if (_imageUrls.Count > 0)
            {
                txtImageCount.Foreground = new SolidColorBrush(Color.FromRgb(39, 174, 96));
            }
            else
            {
                txtImageCount.Foreground = new SolidColorBrush(Color.FromRgb(52, 152, 219));
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Vui long nhap tieu de!", "Thieu thong tin",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtTitle.Focus();
                    return;
                }

                if (txtTitle.Text.Length < 10)
                {
                    MessageBox.Show("Tieu de phai co it nhat 10 ky tu!", "Thong bao",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtTitle.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPrice.Text) || !decimal.TryParse(txtPrice.Text, out decimal price))
                {
                    MessageBox.Show("Vui long nhap gia hop le!", "Thieu thong tin",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtPrice.Focus();
                    return;
                }

                if (price <= 0)
                {
                    MessageBox.Show("Gia phai lon hon 0!", "Gia khong hop le",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtPrice.Focus();
                    return;
                }

                if (price < 1000000)
                {
                    var result = MessageBox.Show(
                        "Gia qua thap (duoi 1 trieu dong).\n\nBan co chac chan?",
                        "Xac nhan gia",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.No)
                    {
                        txtPrice.Focus();
                        return;
                    }
                }

                if (string.IsNullOrWhiteSpace(txtDescription.Text))
                {
                    MessageBox.Show("Vui long nhap mo ta!", "Thieu thong tin",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtDescription.Focus();
                    return;
                }

                if (txtDescription.Text.Length < 20)
                {
                    MessageBox.Show("Mo ta phai co it nhat 20 ky tu!", "Thong bao",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtDescription.Focus();
                    return;
                }

                if (_imageUrls.Count == 0)
                {
                    var result = MessageBox.Show(
                        "Ban chua them hinh anh nao.\n\n" +
                        "Tin dang co hinh anh se duoc uu tien hon!\n\n" +
                        "Ban co muon tiep tuc khong?",
                        "Chua co hinh anh",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.No)
                    {
                        txtImageUrl.Focus();
                        return;
                    }
                }

                var currentUser = CurrentUser.Instance;
                if (currentUser == null)
                {
                    MessageBox.Show("Vui long dang nhap!", "Loi",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    this.Close();
                    return;
                }

                // Extract item type
                var selectedItem = cboItemType.SelectedItem as ComboBoxItem;
                var itemTypeText = selectedItem?.Content.ToString();
                var itemType = itemTypeText?.Contains("Xe") == true ? "Xe" : "Pin";

                // Create post
                var post = new Post
                {
                    UserId = currentUser.UserId,
                    Title = txtTitle.Text.Trim(),
                    Price = price,
                    Description = txtDescription.Text.Trim(),
                    ItemType = itemType,
                    Status = "Dang ban",
                    CreatedAt = DateTime.Now
                };

                _memberService.CreatePost(post, _imageUrls);

                MessageBox.Show(
                    "Dang tin thanh cong!\n\n" +
                    "Tin cua ban dang cho duyet va se hien thi sau it phut.",
                    "Thanh cong",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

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
            var result = MessageBox.Show(
                "Ban co chac muon huy?\n\nMoi thong tin se bi mat!",
                "Xac nhan huy",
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