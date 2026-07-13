using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System.Models
{
    internal class Member : Interfaces.ISearchable
    {

        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime JoinDate { get; set; }
        public Book[] BorrowedBooks { get; set; }

        public Member(int id, string name, string email, DateTime joinDate)
        {
            Id = id;
            Name = name;
            Email = email;
            JoinDate = joinDate;
            BorrowedBooks = new Book[0];
        }
        public Member() { }
        public int Regsiste_Member(string name, string email)
        {
            Id = new Random().Next(1000, 9999);
            Name = name;
            Email = email;
            JoinDate = DateTime.Now;
            BorrowedBooks = new Book[0];
            BorrowedBooksCount = 0;
            return Id;
        }
        public virtual string GetInfo()
        {
            return $"ID: {Id} | Name: {Name} | Email: {Email} | Joined: {JoinDate.ToShortDateString()}";
        }
        public bool MatchesQuery(string query)
        {
            return Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                   Email.Contains(query, StringComparison.OrdinalIgnoreCase);
        }
        private int BorrowedBooksCount;

    }
}
