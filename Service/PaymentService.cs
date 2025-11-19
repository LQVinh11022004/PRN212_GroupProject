using Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class PaymentService
    {
        private PaymentRepository _paymentRepository;

        public PaymentService()
        {
            _paymentRepository = new PaymentRepository();
        }

        public List<Repository.Entities.Payment> GetAllPayments()
        {
            return _paymentRepository.GetAllPayments();
        }
    }
}
