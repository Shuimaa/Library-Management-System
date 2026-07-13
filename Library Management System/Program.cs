using System;
using Library_Management_System.Models;
using Library_Management_System.Services;

namespace Library_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Library library = new Library();

            while (true)
            {
                Console.WriteLine("\n1.Add Book | 2.Register | 3.Borrow | 4.Return | 5.Search | 6.Available | 7.History | 8.Late | 9.View Members| 10.Exit");
                Console.Write("Option: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.Write("Title: "); string t = Console.ReadLine() ?? "";
                        Console.Write("Author: "); string a = Console.ReadLine() ?? "";
                        Console.Write("Year: "); int.TryParse(Console.ReadLine(), out int y);
                        Console.Write("Genre: "); string g = Console.ReadLine() ?? "";
                        library.AddBook(new Book(t, a, y, g));
                        break;

                    case "2":
                        Console.Write("Name: "); string n = Console.ReadLine() ?? "";
                        Console.Write("Email: "); string e = Console.ReadLine() ?? "";
                        Console.Write("Premium? (y/n): "); string p = Console.ReadLine() ?? "";
                        Member m = p.ToLower() == "y" ? new PremiumMember() : new Member();
                        m.Regsiste_Member(n, e);
                        library.RegisterMember(m);
                        break;

                    case "3":
                        Console.Write("Book ID: "); int.TryParse(Console.ReadLine(), out int bId);
                        Console.Write("Member ID: "); int.TryParse(Console.ReadLine(), out int mId);
                        try { library.BorrowBook(bId, mId); }
                        catch (Exception ex) { Console.WriteLine($"[Error] {ex.Message}"); }
                        break;

                    case "4":
                        Console.Write("Book ID: "); int.TryParse(Console.ReadLine(), out int rId);
                        library.ReturnBook(rId);
                        break;

                    case "5":
                        Console.Write("Query: "); string q = Console.ReadLine() ?? "";
                        library.SearchCatalog(q);
                        break;

                    case "6":
                        library.ViewAvailableBooks();
                        break;

                    case "7":
                        Console.Write("Member ID: "); int.TryParse(Console.ReadLine(), out int hId);
                        library.DisplayMemberHistory(hId);
                        break;

                    case "8":
                        library.GenerateLateReport();

                        break;
                    case "9":
                        library.ViewAllMembers();
                        break;

                    case "10":
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }
}