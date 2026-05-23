using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace App
{
    internal class Book
    {
        Program progObj = new Program();
        public Book() 
        {

        }
        public Book(string name, string copies)
        {
            BookName = name;
            BookCopies = int.Parse(copies);
        }
        public string BookName;
        public int BookCopies;
        public int maxBook = 1000;

        public static void SetColor(ConsoleColor color) => Console.ForegroundColor = color;

        public bool AddBook(List<Book> books)
        {
            SetColor(ConsoleColor.Cyan);
            string addBook;
            string quantity;
            int addBookQuantity;
            bool isPresent = false;
            int index=0;
            bool result = false;
            Console.WriteLine("You have entered option 2 (to add a book)...");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("ADD BOOK >");
            Console.WriteLine("----------------");
            Console.WriteLine();
            if(books.Count<maxBook)
            { 
                Console.Write("Enter the name of the book you want to add: ");
                addBook = Console.ReadLine();
                Console.WriteLine("--------------------------------------------------");
                if (progObj.checkValidity(addBook))
                {
                    Console.Write("Enter the copies of book you want to add: ");
                    quantity = Console.ReadLine();
                    Console.WriteLine("--------------------------------------------------");
                    if (CheckNumberValidity(quantity))
                    {
                        addBookQuantity = int.Parse(quantity);
                        for (int i=0;i<books.Count;i++)
                        {
                            if (addBook == books[i].BookName)
                            {
                                isPresent = true;
                                index = i;
                                break;
                            }
                        }

                        if (isPresent)
                        {
                            books[index].BookCopies += addBookQuantity;
                            StreamWriter file = new StreamWriter("BooksFile.txt",append: false);
                            for (int i = 0; i < books.Count; i++)
                            {
                                file.WriteLine(books[i].BookName + "," + books[i].BookCopies);
                            }
                            file.Flush();
                            file.Close();
                        }
                        else
                        {
                            Book newBook = new Book(addBook,quantity);
                            books.Add(newBook);
                            StreamWriter file = new StreamWriter("BooksFile.txt", true);
                            file.WriteLine(newBook.BookName + "," + newBook.BookCopies);
                            file.Flush();
                            file.Close();
                        }
                        result = true;
                    }
                    else
                    {
                        Console.WriteLine("Enter only numeric data for copies of books...");
                    }
                }
                else
                {
                    Console.WriteLine("Enter proper book name...");
                    Last();
                }
            }

            return result;
        }

        public string SearchBook(List<Book> books)
        {
            SetColor(ConsoleColor.Cyan);
            string bookName;
            string result = "";
            Console.WriteLine("You have entered option 1 (to search for a book)...");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("SEARCH BOOK >");
            Console.WriteLine("----------------");
            Console.WriteLine();
            Console.Write("Enter the name of the book you want to search: ");
            bookName = Console.ReadLine();
            Console.WriteLine("--------------------------------------------------");
            if (progObj.checkValidity(bookName))
            {
                bool isPresent = false;
                for (int i= 0;i<books.Count;i++)
                {
                    if (bookName == books[i].BookName)
                    {
                        isPresent = true;
                        result = "Yes!!! " +books[i].BookCopies+ " copies of this book are available..";
                        break;
                    }
                }

                if (!isPresent)
                {
                    result = "No!!! this book is not available..";
                }
            }
            else
            {
                Console.WriteLine("Enter proper book name...");
                Last();
            }

            return result;
        }

        public bool DeleteBook(List<Book> books)
        {
            SetColor(ConsoleColor.Cyan);
            string deleteBook;
            int deleteBookQuantity;
            string quantity;
            bool deleted = false;
            bool isPresent = false;
            Console.WriteLine("You have entered option 3 (to delete a book)...");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("DELETE BOOK >");
            Console.WriteLine("----------------");
            Console.WriteLine();
            Console.Write("Enter the name of the book you want to delete: ");
            deleteBook = Console.ReadLine();
            Console.WriteLine("--------------------------------------------------");

            if (progObj.checkValidity(deleteBook))
            {
                Console.Write("Enter the copies of book you want to delete: ");
                quantity = Console.ReadLine();
                Console.WriteLine("--------------------------------------------------");

                if (CheckNumberValidity(quantity))
                {
                    deleteBookQuantity = int.Parse(quantity);
                    int i = 0;
                    for (int j=0;j<books.Count;j++)
                    {
                        if (deleteBook == books[j].BookName)
                        {
                            isPresent = true;
                            i = j;
                            
                            break;
                        }
                    }

                    if (isPresent)
                    {
                        books[i].BookCopies -= deleteBookQuantity;
                        if (books[i].BookCopies <= 0)
                        {
                            books[i].BookName = "0";
                        }
                        StreamWriter file = new StreamWriter("BooksFile.txt", append: false);
                        for(int j=0;j<books.Count;j++)
                        {
                            if (books[j].BookName != "0")
                            {
                                file.WriteLine(books[j].BookName + "," + books[j].BookCopies);
                            }
                        }
                        file.Flush();
                        file.Close();
                        deleted = true;

                    }
                    else
                    {
                        Console.WriteLine("Book not found...");
                    }
                }
                else
                {
                    Console.WriteLine("Enter only numeric data for copies of books...");
                }
            }
            else
            {
                Console.WriteLine("Enter proper book name...");
                Last();
            }

            return deleted;
        }
        public string DisplayBooks(List<Book> books)
        {
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine("You have entered option 4 (to display all books)...");
            Console.WriteLine("--------------------------------------------------\n");
            Console.WriteLine("DISPLAY BOOKS >");
            Console.WriteLine("----------------\n");
            Console.WriteLine("All available books are:");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("{0,-15} {1,-15} {2,-15}", "Book Name", ":", "Copies");
            Console.WriteLine("--------------------------------------------------");

            for (int i = 0; i < books.Count; i++)
            {
                if (books[i].BookName != "0")
                {
                    Console.WriteLine("{0,-15} {1,-15} {2,-15}", books[i].BookName, ":", books[i].BookCopies);
                    Console.WriteLine("--------------------------------------------------");
                }
            }
            string result = "\nAll available books have been displayed..\n";
            return result;
        }
        public bool IssueBook(List<Book> books,List<Borrowed>borrow,List<User>users)
        {
            SetColor(ConsoleColor.Cyan);
            bool issued =false;
            Console.WriteLine("You have entered option 5 (to issue a book)...");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("ISSUE BOOK >");
            Console.WriteLine("----------------\n");
            Console.Write("Enter the name of the book you want to issue: ");
            string issueBook = Console.ReadLine();
            Console.WriteLine("--------------------------------------------------");
            if (progObj.checkValidity(issueBook))
            {
                bool isBookPresent = false;
                for (int i = 0; i < books.Count; i++)
                {
                    if (issueBook == books[i].BookName)
                    {
                        isBookPresent = true;
                        break;
                    }
                }
                if (isBookPresent)
                {
                    Console.Write("Enter the copies of the book you want to issue: ");
                    string quantity = Console.ReadLine();
                    Console.WriteLine("--------------------------------------------------");

                    if (CheckNumberValidity(quantity))
                    {
                        int issueBookQuantity = int.Parse(quantity);
                        Console.Write("Enter the name of the student to whom the book is being issued: ");
                        string issueStudent = Console.ReadLine();
                        Console.WriteLine("--------------------------------------------------");

                        bool isStudentPresent = false ;
                        for (int i = 0; i <users.Count ; i++)
                        {
                            if (issueStudent == users[i].ID)
                            {
                                isStudentPresent = true;
                                break;
                            }
                        }
                        if (isStudentPresent)
                        {
                            bool isAlreadyIssued = false;
                            for (int i = 0; i < books.Count; i++)
                            {
                                if (issueBook == books[i].BookName)
                                {
                                    for (int j = 0; j < users.Count; j++)
                                    {
                                        int x=0;
                                        if (issueStudent == users[j].ID)
                                        {
                                            
                                            for (int index = 0; index < borrow.Count; index++)
                                            {
                                                if (issueStudent == borrow[index].studentName && issueBook == borrow[index].bookName)
                                                {
                                                    isAlreadyIssued = true;
                                                    x = index;
                                                    break;
                                                }
                                            }
                                            if (isAlreadyIssued)
                                            {
                                                if (books[i].BookCopies >= issueBookQuantity)
                                                {
                                                    books[i].BookCopies = books[i].BookCopies - issueBookQuantity;
                                                    borrow[x].bookCopies += issueBookQuantity;
                                                }
                                                else
                                                {
                                                    Console.WriteLine( "Only " + books[i].BookCopies + " of this book are available which have been issued...");
                                                    Console.WriteLine( "-------------------------------------------------------------------------------------" );
                                                    borrow[x].bookCopies += books[i].BookCopies;
                                                    books[i].BookCopies = 0;
                                                }
                                                if (books[i].BookCopies == 0)
                                                {
                                                    books[i].BookName = "0";
                                                }
                                                File.WriteAllText("BooksFile.txt", string.Empty);
                                                StreamWriter file = new StreamWriter("BooksFile.txt",false);
                                                for (int p = 0; p < books.Count; p++)
                                                {
                                                    if (books[p].BookName != "0") // Skip books marked for deletion
                                                    {
                                                        file.WriteLine(books[p].BookName + "," + books[p].BookCopies);
                                                    }
                                                }
                                                file.Flush();
                                                file.Close();
                                                StreamWriter borrowFile = new StreamWriter("StudentBook.txt", append: false);
                                                for (int p = 0; p < borrow.Count; p++)
                                                {
                                                        borrowFile.WriteLine(borrow[p].studentName + "," + borrow[p].bookName + "," + borrow[p].bookCopies);
                                                    
                                                }
                                                borrowFile.Flush();
                                                borrowFile.Close();
                                                issued = true;
                                                break;
                                            }
                                            else
                                            {
                                                Borrowed newBorrow = new Borrowed(issueStudent, issueBook,quantity);
                                                borrow.Add(newBorrow);
                                                if (books[i].BookCopies >= issueBookQuantity)
                                                {
                                                    books[i].BookCopies = books[i].BookCopies - issueBookQuantity;
                                                }
                                                else
                                                {
                                                    Console.WriteLine("Only " + books[i].BookCopies + " of this book are available which have been issued..");
                                                    Console.WriteLine( "-------------------------------------------------------------------------------------" );

                                                    borrow[i].bookCopies = books[i].BookCopies;
                                                    books[i].BookCopies = 0;
                                                }
                                                if (books[i].BookCopies == 0)
                                                {
                                                    books[i].BookName = "0";
                                                }
                                                File.WriteAllText("BooksFile.txt", string.Empty);
                                                StreamWriter file = new StreamWriter("BooksFile.txt",false);
                                                for (int p = 0; p < books.Count; p++)
                                                {
                                                    if (books[p].BookName != "0") // Skip books marked for deletion
                                                    {
                                                        file.WriteLine(books[p].BookName + "," + books[p].BookCopies);
                                                    }
                                                }
                                                file.Flush();
                                                file.Close();
                                                StreamWriter borrowFile = new StreamWriter("StudentBook.txt", true);
                                                borrowFile.WriteLine(newBorrow.studentName + "," + newBorrow.bookName + "," + newBorrow.bookCopies);
                                                borrowFile.Flush();
                                                borrowFile.Close();
                                                issued = true;
                                                break;
                                            }
                                        }
                                    }
                                }
                                if (issued==true)
                                {
                                    break;
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("This student is not registered...");
                            Last();
                        }
                    }
                    else
                    {
                        Console.WriteLine("Enter only numeric data for copies of books...");
                    }
                }
                else
                {
                    Console.WriteLine("This book is not available...");
                }
            }
            else
            {
                Console.WriteLine("Enter proper book name...");
                Last();
            }
            return issued;
        }
        public string DisplayHistory(List<Book> books,List<Borrowed> borrow)
        {
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine("You have entered option 7 (to display history)...");
            Console.WriteLine("--------------------------------------------------\n");
            Console.WriteLine("DISPLAY HISTORY >");
            Console.WriteLine("----------------\n");

            Console.WriteLine("{0,-15} {1,-15} {2,-15}", "Student", "Book", "Copies");
            Console.WriteLine("---------------------------------------------------");

            for (int i = 0; i < borrow.Count; i++)
            {
                Console.WriteLine("{0,-15} {1,-15} {2,-15}", borrow[i].studentName, borrow[i].bookName, borrow[i].bookCopies);
                Console.WriteLine("---------------------------------------------------");
            }

            string result = "\n\nHistory has been displayed...\n";
            return result;
        }
        public void Last()
        {
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Choose one of the following options: ");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("1. Main Menu.");
            Console.WriteLine("2. Exit.");
            Console.WriteLine("--------------------------------------------------");
            Console.Write("Your option: ");
            char option = Console.ReadKey().KeyChar; 
            Console.WriteLine(); 

            if (option == '1')
            {
                Program.Main(null);
            }
            else
            {
                Environment.Exit(0); 
            }
        }

        public static bool CheckNumberValidity(string num)
        {
            bool result = true;
            for (int i = 0; i<num.Length; i++)
            {
                if (!((num[i] >= '0' && num[i] <= '9')))
                {
                    result = false;
                }
            }
            return result;
        }
        public void ReadBooksData(List<Book> books)
        {
            string record;
            using (StreamReader bookFile = new StreamReader("BooksFile.txt"))
            {
                while ((record = bookFile.ReadLine()) != null)
                {
                    Book book = new Book(
                        progObj.getField(record, 1),
                        progObj.getField(record, 2)
                    );
                    books.Add(book);
                }
            }
        }
    }
}
