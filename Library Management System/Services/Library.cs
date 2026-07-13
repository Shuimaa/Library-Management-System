using Library_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System.Services
{
    internal class Library
    {
        private Book[] books = new Book[10000];
        private Member[] members = new Member[10000];
        private int bookCount = 0;
        private int memberCount = 0;
        private BorrowRecord[] borrowRecords = new BorrowRecord[10000];
        private int borrowCount = 0;
        public Library()
        {
             
            AddBook(new Book("C# Programming", "John Doe", 2023, "Tech"));
            AddBook(new Book("Clean Code", "Robert Martin", 2008, "Tech"));

            Member testMember = new Member();
            testMember.Regsiste_Member("Ahmed", "ahmed@email.com");
            RegisterMember(testMember);
        }

        public void AddBook(Book newBook)
        {
            if (bookCount < books.Length)
            {
                books[bookCount] = newBook;
                bookCount++;
                Console.WriteLine($"[ book added succesfully] : {newBook.Title}");
            }
            else
            {
                Console.WriteLine("Library is full, Cannot add more books");
            }
        }

        public void RegisterMember(Member newMember)
        {
            if (memberCount < members.Length)
            {
                members[memberCount] = newMember;
                memberCount++;
                Console.WriteLine($"[ member added succesfully] : {newMember.Name}");
            }
            else
            {
                Console.WriteLine("Member registration failed, Library is full");
            }
        }

        public void BorrowBook(int bookId, int memberId)
        {
            Book foundBook = null;
            Member foundMember = null;

             
            for (int i = 0; i < bookCount; i++)
            {
                if (books[i].Id == bookId)
                {
                    foundBook = books[i];
                    break;
                }
            }

             
            for (int j = 0; j < memberCount; j++)
            {
                if (members[j].Id == memberId)
                {
                    foundMember = members[j];
                    break;
                }
            }

             
            if (foundBook == null || foundMember == null)
            {
                Console.WriteLine("Book or member not found");
                return;
            }

            if (!foundBook.IsAvailable)
            {
                throw new Exception($"Sorry, the book '{foundBook.Title}' is currently borrowed and unavailable!");
            }

            foundBook.IsAvailable = false;
            BorrowRecord newRecord = new BorrowRecord
            {
                Id = new Random().Next(10000, 99999),
                Book = foundBook,
                Member = foundMember,
                BorrowDate = DateTime.Now,
                ReturnDate = null
            };

            borrowRecords[borrowCount] = newRecord;
            borrowCount++;

            Console.WriteLine($"[Success] Book '{foundBook.Title}' successfully borrowed by {foundMember.Name}.");
        }
        public void ReturnBook(int bookId)
        {
            BorrowRecord targetRecord = null;

            for (int i = 0; i < borrowCount; i++)
            {
                if (borrowRecords[i].Book.Id == bookId && borrowRecords[i].ReturnDate == null)
                {
                    targetRecord = borrowRecords[i];
                    break;
                }
            }

            if (targetRecord == null)
            {
                Console.WriteLine("[Error] No open borrow record found for this book ID.");
                return;
            }

            targetRecord.ReturnDate = DateTime.Now;
            targetRecord.Book.IsAvailable = true;

            Console.WriteLine($"[Success] Book '{targetRecord.Book.Title}' has been returned successfully.");
        }
        public void SearchCatalog(string query)
        {
            Console.WriteLine("Search: " + query);
            bool found = false;

            for (int i = 0; i < bookCount; i++)
            {
                if (books[i].MatchesQuery(query))
                {
                    Console.WriteLine($"[Book] {books[i].GetInfo()}");
                    found = true;
                }
            }

            for (int i = 0; i < memberCount; i++)
            {
                if (members[i].MatchesQuery(query))
                {
                    Console.WriteLine($"[Member] {members[i].GetInfo()}");
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No results found.");
            }
        }
        public void ViewAllMembers()
        {
            Console.WriteLine("\n Registered Members");
            if (memberCount == 0)
            {
                Console.WriteLine("No members registered yet.");
                return;
            }

            for (int i = 0; i < memberCount; i++)
            {
                Console.WriteLine(members[i].GetInfo());
            }
        }
        public void ViewAvailableBooks()
        {
            Console.WriteLine("\n Available Books ");
            bool any = false;

            for (int i = 0; i < bookCount; i++)
            {
                if (books[i].IsAvailable)
                {
                    Console.WriteLine(books[i].GetInfo());
                    any = true;
                }
            }

            if (!any)
            {
                Console.WriteLine("No books available.");
            }
        }
        public void DisplayMemberHistory(int memberId)
        {
            Console.WriteLine($"\nHistory for  Member ID: {memberId} ");
            bool any = false;

            for (int i = 0; i < borrowCount; i++)
            {
                if (borrowRecords[i].Member.Id == memberId)
                {
                    string status = borrowRecords[i].ReturnDate.HasValue ? "Returned" : "Borrowed";
                    Console.WriteLine($"- Book: {borrowRecords[i].Book.Title} | Status: {status}");
                    any = true;
                }
            }

            if (!any)
            {
                Console.WriteLine("No history found.");
            }
        }
        public void GenerateLateReport()
        {
            Console.WriteLine("\n--- Late Report ---");
            bool any = false;

            for (int i = 0; i < borrowCount; i++)
            {
                if (borrowRecords[i].IsLate())
                {
                    Console.WriteLine($"- Member: {borrowRecords[i].Member.Name} | Book: {borrowRecords[i].Book.Title}");
                    any = true;
                }
            }

            if (!any)
            {
                Console.WriteLine("No late books.");
            }
        }
    }
}