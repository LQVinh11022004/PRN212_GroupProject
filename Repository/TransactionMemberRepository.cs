using Microsoft.EntityFrameworkCore;
using Repository.Entities;
using System;

namespace Repository
{
    public class TransactionMemberRepository
    {
        private readonly EvmarketContext _context;

        public TransactionMemberRepository()
        {
            _context = new EvmarketContext();
        }

        // Tao giao dich mua
        public Transaction CreateTransaction(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
            _context.SaveChanges();
            return transaction;
        }

        // Tao thanh toan
        public Payment CreatePayment(Payment payment)
        {
            _context.Payments.Add(payment);
            _context.SaveChanges();
            return payment;
        }

        // Cap nhat trang thai thanh toan
        public void UpdatePaymentStatus(int paymentId, string status)
        {
            var payment = _context.Payments.Find(paymentId);
            if (payment != null)
            {
                payment.Status = status;
                if (status == "Da thanh toan")
                {
                    payment.PaidAt = DateTime.Now;
                }
                _context.SaveChanges();
            }
        }

        // Cap nhat trang thai giao dich
        public void UpdateTransactionStatus(int transId, string status)
        {
            var trans = _context.Transactions.Find(transId);
            if (trans != null)
            {
                trans.Status = status;
                _context.SaveChanges();
            }
        }

        // Tao danh gia
        public void CreateReview(Review review)
        {
            _context.Reviews.Add(review);
            _context.SaveChanges();
        }
    }
}