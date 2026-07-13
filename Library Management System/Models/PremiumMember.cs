using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System.Models
{
    internal class PremiumMember : Member
    {
        public int MaxBorrowLimit { get; set; } = 10;
        public int LoanDays { get; set; } = 30;
        public override string GetInfo()
        {
             
            return base.GetInfo() + $", Max Borrow Limit: {MaxBorrowLimit}, Loan Days: {LoanDays}";
        }
    }
}
