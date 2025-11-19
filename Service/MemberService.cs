using System;
using System.Collections.Generic;
using System.Linq;
using Repository;
using Repository.Entities;

namespace Service
{
    public class MemberService
    {
        private readonly MemberRepository _memberRepo = new();
        private readonly MemberPostRepository _postRepo = new();
        private readonly SearchRepository _searchRepo = new();
        private readonly TransactionMemberRepository _transRepo = new();

        // Quan ly tai khoan
        public User GetProfile(int userId) => _memberRepo.GetUserById(userId);

        public void UpdateProfile(User user) => _memberRepo.UpdateProfile(user);

        public MemberStatistics GetMemberStats(int userId)
        {
            var posts = _postRepo.GetUserPosts(userId);
            var transactions = _memberRepo.GetUserTransactions(userId);
            var avgRating = _memberRepo.GetAverageRating(userId);

            return new MemberStatistics
            {
                TotalPosts = posts.Count,
                ActivePosts = posts.Count(p => p.Status == "Dang ban"),
                SoldPosts = posts.Count(p => p.Status == "Da ban"),
                TotalBought = transactions.Count(t => t.BuyerId == userId && t.Status == "Hoan tat"),
                TotalSold = transactions.Count(t => t.SellerId == userId && t.Status == "Hoan tat"),
                AverageRating = avgRating
            };
        }

        // Quan ly tin dang
        public void CreatePost(Post post, List<string> imageUrls)
        {
            _postRepo.CreatePost(post);

            if (imageUrls != null && imageUrls.Count > 0)
            {
                var images = imageUrls.Select(url => new Image
                {
                    PostId = post.PostId,
                    ImageUrl = url
                }).ToList();

                _postRepo.AddImages(images);
            }
        }

        public List<Post> GetMyPosts(int userId) => _postRepo.GetUserPosts(userId);

        public void UpdatePost(Post post) => _postRepo.UpdatePost(post);

        public void DeletePost(int postId) => _postRepo.DeletePost(postId);

        // Tim kiem
        public List<Post> SearchPosts(string keyword, string itemType, decimal? minPrice, decimal? maxPrice, string status)
        {
            return _searchRepo.SearchPosts(keyword, itemType, minPrice, maxPrice, status);
        }

        // AI goi y gia (don gian - lay trung binh)
        public decimal SuggestPrice(string itemType)
        {
            return _searchRepo.GetAveragePrice(itemType);
        }

        // Giao dich
        public Transaction BuyPost(int postId, int buyerId, int sellerId, decimal finalPrice)
        {
            var transaction = new Transaction
            {
                PostId = postId,
                BuyerId = buyerId,
                SellerId = sellerId,
                FinalPrice = finalPrice,
                Status = "Dang xu ly",
                CreatedAt = DateTime.Now
            };

            return _transRepo.CreateTransaction(transaction);
        }

        public Payment CreatePayment(int transId, decimal amount, string method)
        {
            var payment = new Payment
            {
                TransId = transId,
                Amount = amount,
                Method = method,
                Status = "Chua thanh toan"
            };

            return _transRepo.CreatePayment(payment);
        }

        public void CompletePayment(int paymentId, int transId)
        {
            _transRepo.UpdatePaymentStatus(paymentId, "Da thanh toan");
            _transRepo.UpdateTransactionStatus(transId, "Hoan tat");
        }

        // Danh gia
        public void CreateReview(int transId, int fromUserId, int toUserId, int rating, string comment)
        {
            var review = new Review
            {
                TransId = transId,
                FromUserId = fromUserId,
                ToUserId = toUserId,
                Rating = rating,
                Comment = comment,
                CreatedAt = DateTime.Now
            };

            _transRepo.CreateReview(review);
        }

        public List<Transaction> GetMyTransactions(int userId) => _memberRepo.GetUserTransactions(userId);

        public List<Review> GetMyReviews(int userId) => _memberRepo.GetUserReviews(userId);

        public class ReviewViewModel
        {
            public int ReviewId { get; set; }
            public int Rating { get; set; }
            public string Comment { get; set; }
            public DateTime? CreatedAt { get; set; }
            public string FromUserName { get; set; }
        }

        public List<ReviewViewModel> GetMyReviewsWithUserNames(int userId)
        {
            var repo = new MemberRepository();
            var reviews = repo.GetUserReviews(userId);
            var accountRepo = new AccountRepository();

            var result = new List<ReviewViewModel>();

            foreach (var review in reviews)
            {
                var fromUser = accountRepo.GetUserById(review.FromUserId);
                result.Add(new ReviewViewModel
                {
                    ReviewId = review.ReviewId,
                    Rating = review.Rating ?? 0,
                    Comment = review.Comment,
                    CreatedAt = review.CreatedAt,
                    FromUserName = fromUser?.FullName ?? "Unknown"
                });
            }

            return result;
        }

    }

    public class MemberStatistics
    {
        public int TotalPosts { get; set; }
        public int ActivePosts { get; set; }
        public int SoldPosts { get; set; }
        public int TotalBought { get; set; }
        public int TotalSold { get; set; }
        public double AverageRating { get; set; }
    }
}