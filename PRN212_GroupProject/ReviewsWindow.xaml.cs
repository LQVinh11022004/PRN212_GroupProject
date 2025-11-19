using Repository.Entities;
using Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using static Service.MemberService;

namespace PRN212_GroupProject
{
    public partial class ReviewsWindow : Window
    {
        private readonly MemberService _memberService = new();

        public ReviewsWindow()
        {
            InitializeComponent();
            LoadReviews();
        }

        private void LoadReviews()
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

                // Use Service layer - CORRECT WAY
                var reviewViewModels = _memberService.GetMyReviewsWithUserNames(currentUser.UserId);

                // Update stats
                txtTotalReviews.Text = reviewViewModels.Count.ToString();
                if (reviewViewModels.Count > 0)
                {
                    var avgRating = reviewViewModels.Average(r => r.Rating);
                    txtAvgRating.Text = avgRating.ToString("F1");
                    txt5Stars.Text = reviewViewModels.Count(r => r.Rating == 5).ToString();
                    txtLowStars.Text = reviewViewModels.Count(r => r.Rating < 5).ToString();
                }
                else
                {
                    txtAvgRating.Text = "0.0";
                    txt5Stars.Text = "0";
                    txtLowStars.Text = "0";
                }

                // Display reviews
                if (pnlReviews != null)
                {
                    pnlReviews.Children.Clear();

                    if (reviewViewModels.Count == 0)
                    {
                        var noReviewText = new TextBlock
                        {
                            Text = "Chua co danh gia nao!",
                            FontSize = 16,
                            Foreground = new SolidColorBrush(Colors.Gray),
                            HorizontalAlignment = HorizontalAlignment.Center,
                            Margin = new Thickness(0, 50, 0, 0)
                        };
                        pnlReviews.Children.Add(noReviewText);
                    }
                    else
                    {
                        foreach (var reviewVM in reviewViewModels)
                        {
                            var reviewCard = CreateReviewCard(reviewVM);
                            pnlReviews.Children.Add(reviewCard);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Loi: {ex.Message}\n\nChi tiet: {ex.InnerException?.Message}", "Loi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private Border CreateReviewCard(ReviewViewModel reviewVM)
        {
            var border = new Border
            {
                Background = new SolidColorBrush(Color.FromRgb(249, 249, 249)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(224, 224, 224)),
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(15),
                Margin = new Thickness(0, 0, 0, 10)
            };

            var grid = new Grid();
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Header: Rating and Date
            var headerPanel = new StackPanel { Orientation = Orientation.Horizontal };

            var starsText = new TextBlock
            {
                Text = GetStars(reviewVM.Rating),
                FontSize = 18,
                Foreground = new SolidColorBrush(Color.FromRgb(243, 156, 18))
            };
            headerPanel.Children.Add(starsText);

            var ratingText = new TextBlock
            {
                Text = $" {reviewVM.Rating}/5",
                FontSize = 14,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(52, 152, 219)),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(5, 0, 0, 0)
            };
            headerPanel.Children.Add(ratingText);

            var dateText = new TextBlock
            {
                Text = $" - {reviewVM.CreatedAt:dd/MM/yyyy}",
                FontSize = 12,
                Foreground = new SolidColorBrush(Colors.Gray),
                VerticalAlignment = VerticalAlignment.Center
            };
            headerPanel.Children.Add(dateText);

            Grid.SetRow(headerPanel, 0);
            grid.Children.Add(headerPanel);

            // From User
            var fromText = new TextBlock
            {
                Text = $"Tu: {reviewVM.FromUserName}",
                FontSize = 13,
                Foreground = new SolidColorBrush(Colors.Gray),
                Margin = new Thickness(0, 5, 0, 5)
            };
            Grid.SetRow(fromText, 1);
            grid.Children.Add(fromText);

            // Comment
            if (!string.IsNullOrEmpty(reviewVM.Comment))
            {
                var commentText = new TextBlock
                {
                    Text = reviewVM.Comment,
                    FontSize = 14,
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new Thickness(0, 5, 0, 0)
                };
                Grid.SetRow(commentText, 2);
                grid.Children.Add(commentText);
            }

            border.Child = grid;
            return border;
        }

        private string GetStars(int rating)
        {
            return new string('⭐', rating) + new string('☆', 5 - rating);
        }
    }
}