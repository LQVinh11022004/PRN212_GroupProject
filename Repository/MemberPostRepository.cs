using Microsoft.EntityFrameworkCore;
using Repository.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Repository
{
    public class MemberPostRepository
    {
        private readonly EvmarketContext _context;

        public MemberPostRepository()
        {
            _context = new EvmarketContext();
        }

        // Dang tin
        public void CreatePost(Post post)
        {
            _context.Posts.Add(post);
            _context.SaveChanges();
        }

        // Lay tin cua user
        public List<Post> GetUserPosts(int userId)
        {
            return _context.Posts
                .Include(p => p.Images)
                .Where(p => p.UserId == userId)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();
        }

        // Cap nhat tin
        public void UpdatePost(Post post)
        {
            _context.Posts.Update(post);
            _context.SaveChanges();
        }

        // Xoa tin
        public void DeletePost(int postId)
        {
            var post = _context.Posts.Find(postId);
            if (post != null)
            {
                _context.Posts.Remove(post);
                _context.SaveChanges();
            }
        }

        // Them hinh anh
        public void AddImages(List<Image> images)
        {
            _context.Images.AddRange(images);
            _context.SaveChanges();
        }
    }
}