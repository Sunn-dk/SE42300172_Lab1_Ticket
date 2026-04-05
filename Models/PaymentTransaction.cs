using System;

namespace TVM_System.Models
{
    public class PaymentTransaction
    {
        public Guid TransactionID { get; set; }
        public string PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public string PaymentStatus { get; set; } // Pending, Success, Timeout
    }
}