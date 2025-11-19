using Microsoft.EntityFrameworkCore;
using Repository.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository
{
    public class PaymentRepository
    {
        private EvmarketContext _context;

        public PaymentRepository()
        {
            _context = new EvmarketContext();
        }

        public List<Payment> GetAllPayments()
        {
            return _context.Payments
                .Include(p => p.Trans)
                    .ThenInclude(t => t.Post)
                .ToList();
        }
    }
}
