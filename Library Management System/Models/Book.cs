using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System.Models
{
    internal class Book : LibraryItem, Interfaces.ISearchable
    {

        public string Author { get; set; }

        public int Year { get; set; }

        public string Genre { get; set; }

        public bool IsAvailable { get; set; }
        public int Id { get; set; }

        public bool MatchesQuery(string query)
        {
            return Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                   Author.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                   Genre.Contains(query, StringComparison.OrdinalIgnoreCase);
        }
         
        public Book(string title, string author, int year, string genre)
        {
            Id = new Random().Next(10000, 99999);
            Title = title;
            Author = author;
            Year = year;
            Genre = genre;
            IsAvailable = true;  
        }

        public override string GetInfo()
        {
            return $"ID: {Id} ,Title: {Title}, Author: {Author}, Year: {Year}, Genre: {Genre}, Available: {IsAvailable}";
        }
    }
}
