using System;

namespace LombardApp.Models
{
    public class Pawn
    {
        public int PawnID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public DateTime PawnDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal PawnAmount { get; set; }
        public decimal InterestRate { get; set; }
        public bool IsReturned { get; set; }

        public decimal CalculateInterest()
        {
            if (IsReturned) return 0;

            var days = (DateTime.Now - PawnDate).Days;
            var monthlyInterest = PawnAmount * (InterestRate / 100);
            return monthlyInterest * (days / 30.0m);
        }
    }
}