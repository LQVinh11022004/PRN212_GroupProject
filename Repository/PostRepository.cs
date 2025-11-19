using Microsoft.EntityFrameworkCore;
using Repository.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class PostRepository
    {
        private EvmarketContext _context;
        public PostRepository()
        {
            _context = new EvmarketContext();
        }

        public List<Post> GetAllPosts()
        {
            return _context.Posts
                .Include(p => p.User)
                .Include(p => p.Images)
                .ToList();
        }

        public List<Post> GetPendingPosts()
        {
            return _context.Posts
                .Where(p => p.Status == "Đang bán")
                .Include(p => p.User)
                .ToList();
        }

        public void DeletePost(int postId)
        {
            var post = _context.Posts.Find(postId);
            if (post != null)
            {
                _context.Posts.Remove(post);
                _context.SaveChanges();
            }
        }

        public List<Post> GetPostsByStatus(string status)
        {
            return _context.Posts
                .Where(p => p.Status == status)
                .Include(p => p.User)
                .ToList();
        }

        public void UpdateStatus(int postId, string newStatus)
        {
            var post = _context.Posts.Find(postId);
            if (post != null)
            {
                post.Status = newStatus;
                _context.SaveChanges();
            }
        }
    }
}
