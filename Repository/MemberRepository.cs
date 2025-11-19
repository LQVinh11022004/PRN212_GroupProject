using Microsoft.EntityFrameworkCore;
using Repository.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Repository
{
    public class MemberRepository
    {
        private readonly EvmarketContext _context;

        public MemberRepository()
        {
            _context = new EvmarketContext();
        }

        // Quan ly tai khoan
        public User GetUserById(int userId)
        {
            return _context.Users.Find(userId);
        }

        public void UpdateProfile(User user)
        {
            try
            {
                // Detach any existing tracked entity
                var existingEntity = _context.Users.Local.FirstOrDefault(u => u.UserId == user.UserId);
                if (existingEntity != null)
                {
                    _context.Entry(existingEntity).State = EntityState.Detached;
                }

                // Now attach and update
                _context.Users.Update(user);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                throw new Exception($"Loi cap nhat profile: {ex.Message}", ex);
            }
        }

        // Lich su giao dich
        public List<Transaction> GetUserTransactions(int userId)
        {
            return _context.Transactions
                .Include(t => t.Post)
                .Include(t => t.Buyer)
                .Include(t => t.Seller)
                .Where(t => t.BuyerId == userId || t.SellerId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToList();
        }

        // Danh gia cua user
        // Danh gia cua user - WITHOUT navigation properties
        public List<Review> GetUserReviews(int userId)
        {
            using (var context = new EvmarketContext())
            {
                return context.Reviews
                    .Where(r => r.ToUserId == userId)
                    .OrderByDescending(r => r.CreatedAt)
                    .ToList();
            }
        }

        // Tinh diem trung binh
        public double GetAverageRating(int userId)
        {
            using (var context = new EvmarketContext())
            {
                var reviews = context.Reviews.Where(r => r.ToUserId == userId);
                return reviews.Any() ? reviews.Average(r => r.Rating ?? 0) : 0;
            }
        }
    }
}