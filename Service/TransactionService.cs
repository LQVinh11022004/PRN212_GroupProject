using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Repository;
using Repository.Entities;

namespace Service
{
    public class TransactionService
    {
        private TransactionRepository _repo;
        public TransactionService()
        {
            _repo = new TransactionRepository();
        }

        public List<Transaction> GetAllTransactions()
        {
            return _repo.GetAllTransactions();
        }
    }
}
