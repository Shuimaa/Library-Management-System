using System;

namespace Library_Management_System.Models
{
    internal class BorrowRecord
    {
        public int Id { get; set; }
        public Book? Book { get; set; }
        public Member? Member { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }

        public bool IsLate()
        {
            if (ReturnDate != null)
            {
                return false;
            }

            return (DateTime.Now - BorrowDate).TotalDays > 14;
        }
    }
}