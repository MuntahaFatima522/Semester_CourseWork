using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App
{
    internal class Admin
    {
        Program progObj = new Program();
        Book bookObj = new Book();
        public bool AdminLogin()
        {
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine("ADMIN LOGIN > ");
            Console.WriteLine("----------------");
            Console.WriteLine();
            string password;
            Console.Write("Enter admin password: ");
            password = Console.ReadLine();
            if (password == "admin_pass123")
            {
                return true;
            }
            else
            {
                return false;
            };
        }
        public static void SetColor(ConsoleColor color) => Console.ForegroundColor = color;

        public char AdminMenu()
        {
            SetColor(ConsoleColor.Cyan);
            char option;
            Console.WriteLine("ADMIN MENU >");
            Console.WriteLine("----------------");
            Console.WriteLine();
            Console.WriteLine("Select one of the following options: ");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("1. Search for a book.");
            Console.WriteLine("2. Add a book.");
            Console.WriteLine("3. Delete a book.");
            Console.WriteLine("4. Display all books.");
            Console.WriteLine("5. Issue a book.");
            Console.WriteLine("6. Display History.");
            Console.WriteLine("7. Exit.");
            Console.WriteLine("--------------------------------------------------");
            Console.Write("Your option: ");
            option= char.Parse(Console.ReadLine());
            return option;
        }

        public void AdminOptions(List<Book> books,List<Borrowed> borrow,List<User> users)
        {
            SetColor(ConsoleColor.Cyan);
            Console.Clear();
            progObj.Header();
            char option = AdminMenu();
            Console.Clear();
            progObj.Header();
            switch (option)
            {
                case '1':
                    Console.WriteLine(bookObj.SearchBook(books));
                    AdminEnd(books,borrow,users);
                    break;
                case '2':
                    if (bookObj.AddBook(books))
                    {
                        Console.WriteLine("Book has been added successfully...");
                    }
                    else if (books.Count >= bookObj.maxBook)
                    {
                        Console.WriteLine("No more books can be added!! Delete some unnecessary books to add new ones...");
                    }
                    AdminEnd(books,borrow,users);
                    break;
                case '3':
                    if (bookObj.DeleteBook(books))
                    {
                        Console.WriteLine("Book has been deleted successfully...");
                    }
                    AdminEnd(books,borrow,users);
                    break;
                case '4':
                    Console.WriteLine(bookObj.DisplayBooks(books));
                    AdminEnd(books,borrow,users);
                    break;
                case '5':
                    if (bookObj.IssueBook(books,borrow,users))
                    {
                        Console.WriteLine("Book has been issued successfully...");
                    }
                    AdminEnd(books,borrow,users);
                    break;
                case '6':
                    Console.WriteLine(bookObj.DisplayHistory(books,borrow));
                    AdminEnd(books,borrow,users);
                    break;
                case '7':
                    Environment.Exit(0);
                    break;
                default:
                    Program.SetColor(ConsoleColor.Red);
                    Console.WriteLine("Wrong option...");
                    AdminEnd(books,borrow,users);
                    break;
            }
        }

        public void AdminEnd(List<Book> books,List<Borrowed> borrow,List<User> users)
        {
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine();
            Console.WriteLine("Choose an option: ");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("1. Main Menu ");
            Console.WriteLine("2. Admin Menu ");
            Console.WriteLine("3. Exit ");
            Console.WriteLine("--------------------------------------------------");
            char option = char.Parse(Console.ReadLine());

            if (option == '1')
            {
                Program.Main(null);
            }
            else if (option == '2')
            {
                AdminOptions(books,borrow,users);
            }
            else if(option=='3')
            {
                Environment.Exit(0);
            }
        }
    }
}
