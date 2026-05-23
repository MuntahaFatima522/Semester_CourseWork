using System;
using System.Collections.Generic;

namespace Signup_Login
{
    internal class Program
    {
        static List<User> users = new List<User>();

        static void Main(string[] args)
        {
            User userObj = new User();
            userObj.ReadStudentData(users);

            int option;
            option = Menu();
            if (option == 1)
            {
                userObj.SignIn(users);
            }
            else if (option == 2)
            {
                userObj.SignUp(users);
            }
            else if (option == 2)
            {
                Environment.Exit(0);
            }
            else
            {
                Console.WriteLine("Choose only available options..");
            }
        }

        static int Menu()
        {
            Console.WriteLine("Menu >");
            Console.WriteLine("----------------");
            Console.WriteLine();
            int option;
            Console.WriteLine("Choose one of the following options: ");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("1. Sign In");
            Console.WriteLine("2. Sign Up");
            Console.WriteLine("3. Exit");
            Console.WriteLine("--------------------------------------------------");
            Console.Write("Your Option: ");
            option = int.Parse(Console.ReadLine());
            return option;
        }
    }
}