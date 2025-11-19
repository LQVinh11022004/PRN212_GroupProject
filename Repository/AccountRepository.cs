using Microsoft.EntityFrameworkCore;
using Repository.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class AccountRepository
    {
        private EvmarketContext _context;

        public AccountRepository()
        {
            _context = new EvmarketContext();
        }

        public User? Authenticate(string email, string password)
        {
            return _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
        }

        public List<User> GetAllUsers()
        {
            return _context.Users.ToList();
        }

        public void UpdateRole(int userId, string role)
        {
            var user = _context.Users.Find(userId);
            if (user != null)
            {
                user.Role = role;
                _context.SaveChanges();
            }
        }

        // Dùng Description để ghi chú "Locked" thay vì thêm cột mới
        public void LockUser(int userId)
        {
            var user = _context.Users.Find(userId);
            if (user != null)
            {
                // Có thể đổi Role thành "Locked" hoặc dùng cách khác
                user.Role = "Locked";
                _context.SaveChanges();
            }
        }

        // Get user by ID without tracking
        public User GetUserById(int userId)
        {
            using(var context = new EvmarketContext())
            {
                return context.Users
                    .AsNoTracking()
                    .FirstOrDefault(u => u.UserId == userId);
            }
        }

        public void UnlockUser(int userId)
        {
            var user = _context.Users.Find(userId);
            if (user != null)
            {
                user.Role = "Member"; // Trả về Member
                _context.SaveChanges();
            }
        }

    
    }
}
