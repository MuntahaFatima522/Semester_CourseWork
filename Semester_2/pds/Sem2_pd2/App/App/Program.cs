using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App
{
    internal class Program
    {
        static List<User> users = new List<User>();
        static List<Book> books = new List<Book>();
        static List<Borrowed> borrow = new List<Borrowed>();

        public static void Main(string[] args)
        {
            User userObj = new User();
            Admin adminObj = new Admin();
            Book bookObj = new Book();
            Borrowed borrowObj = new Borrowed();
            Program progObj = new Program();
            userObj.ReadStudentData(users);
            bookObj.ReadBooksData(books);
            borrowObj.ReadStudentBookData(borrow);
            SetColor(ConsoleColor.Cyan);
            progObj.PrintHeader();
            char option = Menu();
            Console.Clear();
            progObj.Header();
        if (option == '1') 
        {
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine("You have entered option 1 i.e. Admin.");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine();

            if (adminObj.AdminLogin())
            {
                char key;
                Console.Clear();
                progObj.Header();
                SetColor(ConsoleColor.Cyan);
                Console.WriteLine("ADMIN LOGIN >");
                Console.WriteLine("----------------");
                Console.WriteLine();
                Console.WriteLine("Congratulations!!!! You have successfully logged in as admin...");
                Console.WriteLine("------------------------------------------------------------------");
                Console.WriteLine();
                Console.WriteLine("Press 'm' to display menu..");
                key = char.Parse(Console.ReadLine());

                if (key == 'm' || key == 'M')
                {
                    adminObj.AdminOptions(books,borrow,users);
                }
                else
                {
                    progObj.ShowErrorOption();
                }
            }
            else
            {
                progObj.ShowErrorOption();
            }
        }
        else if (option == '2') 
        {
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine("You have entered option 2 i.e. Student.");
            Console.WriteLine("--------------------------------------------------");
            userObj.SignIn(users);
            }
        else if (option == '3') 
        {
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine("You have entered option 3 i.e. Not Registered.");
            Console.WriteLine("--------------------------------------------------");
            userObj.SignUp(users);
        }
        else if (option == '4')  
        {
            Environment.Exit(0);
        }
        else
        {
            progObj.ShowErrorOption();
        }
    }

    public  void ShowErrorOption()
    {
        Console.WriteLine();
        SetColor(ConsoleColor.Cyan);
        Console.WriteLine("Wrong option...");
        Console.WriteLine();
        Console.WriteLine("Choose one of the following options: ");
        Console.WriteLine("--------------------------------------------------");
        Console.WriteLine("1. Main Menu.");
        Console.WriteLine("2. Exit.");
        Console.WriteLine("--------------------------------------------------");

        char option = char.Parse(Console.ReadLine());
        if (option == '1')
        {
            Main(null);
        }
        else
        {
            Environment.Exit(0);
        }
    }

        public static void SetColor(ConsoleColor color) => Console.ForegroundColor = color;
        public void PrintHeader()
        {
            Console.Clear();
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine("                                         _      _____ ____  _____            _______     __                                     ");
            Console.WriteLine("                                        | |    |_   _|  _ \\|  __ \\     /\\   |  __ \\ \\   / /                                ");
            Console.WriteLine("                                        | |      | | | |_) | |__) |   /  \\  | |__) \\ \\_/ /                                   ");
            Console.WriteLine("                                        | |      | | |  _ <|  _  /   / /\\ \\ |  _  / \\   /                                    ");
            Console.WriteLine("                                        | |____ _| |_| |_) | | \\ \\  / ____ \\| | \\ \\  | |                                   ");
            Console.WriteLine("                                __  __  |______|_____|____/|_| _\\_\\/_/____\\_\\_| _\\_\\_|_|_ _   _ _______                   ");
            SetColor(ConsoleColor.Yellow);
            Console.WriteLine("                               |  \\/  |   /\\   | \\ | |   /\\   / ____|  ____|  \\/  |  ____| \\ | |__   __|                  ");
            Console.WriteLine("                               | \\  / |  /  \\  |  \\| |  /  \\ | |  __| |__  | \\  / | |__  |  \\| |  | |                     ");
            Console.WriteLine("                               | |\\/| | / /\\ \\ | . ` | / /\\ \\| | |_ |  __| | |\\/| |  __| | . ` |  | |                     ");
            Console.WriteLine("                               | |  | |/ ____ \\| |\\  |/ ____ \\ |__| | |____| |  | | |____| |\\  |  | |                       ");
            Console.WriteLine("                               |_|  |_/_/   _\\_\\_|_\\_/_/____\\_\\_____|______|_| _|_|______|_| \\_|  |_|                     ");
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine("                                           / ____\\ \\   / / ____|__   __|  ____|  \\/  |                                       ");
            Console.WriteLine("                                          | (___  \\ \\_/ / (___    | |  | |__  | \\  / |                                       ");
            Console.WriteLine("                                           \\___ \\  \\   / \\___ \\   | |  |  __| | |\\/| |                                    ");
            Console.WriteLine("                                           ____) |  | |  ____) |  | |  | |____| |  | |                                          ");
            Console.WriteLine("                                          |_____/   |_| |_____/   |_|  |______|_|  |_|                                          ");
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            SetColor(ConsoleColor.White);
        }

        public void Header()
        {
            SetColor(ConsoleColor.Yellow);
            Console.WriteLine("                               -----<<<< LIBRARY MANAGEMENT SYSTEM >>>>-----           ");
            Console.WriteLine();
            Console.WriteLine();
            SetColor(ConsoleColor.White);
        }

        static char Menu()
        {
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine("Select one of the following options number: ");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("1.\t Admin");
            Console.WriteLine("2.\t Student");
            Console.WriteLine("3.\t Not Registered");
            Console.WriteLine("4.\t Exit.");
            Console.WriteLine("--------------------------------------------------");
            Console.Write("Your option: ");
            return Console.ReadKey().KeyChar;
        }
        public bool checkValidity(string word)
        {
            bool result = true;
            for (int i = 0; i < word.Length; i++)
            {
                if (!((word[i] >= 'a' && word[i] <= 'z') || (word[i] >= 'A' && word[i] <= 'Z') || (word[i] == ' ')))
                {
                    result = false;
                    break;
                }
            }
            return result;
        }
        public string getField(string record, int field)
        {
            int commaCount = 1;
            string item = "";
            int length = record.Length;
            for (int x = 0; x < length; x++)
            {
                if (record[x] == ',')
                {
                    commaCount++;
                }
                else if (commaCount == field)
                {
                    item += record[x];
                }
            }
            return item;
        }
    }
}
