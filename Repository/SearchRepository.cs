using Microsoft.EntityFrameworkCore;
using Repository.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Repository
{
    public class SearchRepository
    {
        private readonly EvmarketContext _context;

        public SearchRepository()
        {
            _context = new EvmarketContext();
        }

        public List<Post> SearchPosts(string keyword, string itemType, decimal? minPrice, decimal? maxPrice, string status)
        {
            var query = _context.Posts
                .Include(p => p.User)
                .Include(p => p.Images)
                .AsQueryable();

            // Filter by keyword
            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(p => p.Title.Contains(keyword) || p.Description.Contains(keyword));
            }

            // Filter by item type
            if (!string.IsNullOrEmpty(itemType) && itemType != "Tat ca")
            {
                query = query.Where(p => p.ItemType == itemType);
            }

            // Filter by price range
            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }

            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

            // Filter by status
            if (!string.IsNullOrEmpty(status) && status != "Tat ca")
            {
                query = query.Where(p => p.Status == status);
            }
            else
            {
                query = query.Where(p => p.Status == "Dang ban");
            }

            return query.OrderByDescending(p => p.CreatedAt).ToList();
        }

        // Gia trung binh theo loai
        public decimal GetAveragePrice(string itemType)
        {
            var posts = _context.Posts.Where(p => p.ItemType == itemType && p.Status == "Dang ban");
            return posts.Any() ? posts.Average(p => p.Price) : 0;
        }
    }
}