using System;
using System.Collections.Generic;
using System.Linq;
using Repository;
using Repository.Entities;

namespace Service
{
    public class AdminService
    {
        private readonly AccountRepository _accountRepo = new();
        private readonly PostRepository _postRepo = new();
        private readonly TransactionRepository _transRepo = new();
        private readonly PaymentRepository _paymentRepo = new();

        // User Management
        public List<User> GetAllUsers() => _accountRepo.GetAllUsers();
        public void UpdateUserRole(int userId, string role) => _accountRepo.UpdateRole(userId, role);
        public void LockUser(int userId) => _accountRepo.LockUser(userId);
        public void UnlockUser(int userId) => _accountRepo.UnlockUser(userId);

        // Post Management
        public List<Post> GetAllPosts() => _postRepo.GetAllPosts();
        public void UpdatePostStatus(int postId, string status) => _postRepo.UpdateStatus(postId, status);
        public void DeletePost(int postId) => _postRepo.DeletePost(postId);

        // Transaction & Payment
        public List<Transaction> GetAllTransactions() => _transRepo.GetAllTransactions();
        public List<Payment> GetAllPayments() => _paymentRepo.GetAllPayments();

        // Statistics - FIX TotalRevenue
        public AdminStatistics GetStatistics()
        {
            var posts = GetAllPosts();
            var transactions = GetAllTransactions();
            var payments = GetAllPayments();
            var users = GetAllUsers();

            return new AdminStatistics
            {
                TotalUsers = users.Count,
                TotalAdmins = users.Count(u => u.Role == "Admin"),
                TotalMembers = users.Count(u => u.Role == "Member"),
                LockedUsers = users.Count(u => u.Role == "Locked"),

                TotalPosts = posts.Count,
                ActivePosts = posts.Count(p => p.Status == "Dang ban"),
                SoldPosts = posts.Count(p => p.Status == "Da ban"),

                TotalTransactions = transactions.Count,
                CompletedTransactions = transactions.Count(t => t.Status == "Hoan tat"),
                ProcessingTransactions = transactions.Count(t => t.Status == "Dang xu ly"),

                TotalPayments = payments.Count,
                PaidPayments = payments.Count(p => p.Status == "Da thanh toan"),

                // FIX: Calculate revenue from Payments (not Transactions)
                TotalRevenue = payments
                    .Where(p => p.Status == "Da thanh toan")
                    .Sum(p => p.Amount)
            };
        }
    }

    public class AdminStatistics
    {
        public int TotalUsers { get; set; }
        public int TotalAdmins { get; set; }
        public int TotalMembers { get; set; }
        public int LockedUsers { get; set; }

        public int TotalPosts { get; set; }
        public int ActivePosts { get; set; }
        public int SoldPosts { get; set; }

        public int TotalTransactions { get; set; }
        public int CompletedTransactions { get; set; }
        public int ProcessingTransactions { get; set; }

        public int TotalPayments { get; set; }
        public int PaidPayments { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}