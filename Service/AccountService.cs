using Repository;
using Repository.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class AccountService
    {
        private AccountRepository _repo;

        public AccountService()
        {
            _repo = new AccountRepository();
        }

        public User? Authenticate(string email, string password)
        {
            return _repo.Authenticate(email, password);
        }

        public List<User> GetAllUsers()
        {
            return _repo.GetAllUsers();
        }

        public User GetUserById(int userId)
        {
            return _repo.GetUserById(userId);
        }

    }
}
