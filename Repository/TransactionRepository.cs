using Microsoft.EntityFrameworkCore;
using Repository.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class TransactionRepository
    {
        private EvmarketContext _context;
        public TransactionRepository()
        {
            _context = new EvmarketContext();
        }

        public List<Transaction> GetAllTransactions()
        {
            return _context.Transactions
                .Include(t => t.Post)
                .Include(t => t.Buyer)
                .Include(t => t.Seller)
                .ToList();
        }
    }
}
