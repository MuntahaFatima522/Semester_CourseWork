using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App
{
    internal class User
    {
        Program progObj = new Program();
        public string ID;
        public string Password;

        public User() { }

        public User(string id, string pass)
        {
            ID = id;
            Password = pass;
        }
        public static void SetColor(ConsoleColor color) => Console.ForegroundColor = color;

        public void SignIn(List<User> users)
        {
            Console.Clear();
            progObj.Header();
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine("Sign In >");
            Console.WriteLine("----------------");
            Console.WriteLine();
            string ID;
            bool isIDPresent = false;
            Console.Write("Enter Student ID: ");
            ID = Console.ReadLine();
            Console.WriteLine("--------------------------------------------------");
            for (int i = 0; i < users.Count; i++)
            {
                if (ID == users[i].ID)
                {
                    isIDPresent = true;
                    break;
                }
            }
            if (!isIDPresent)
            {
                Console.WriteLine("This ID is not registered..\n");
                char option;
                Console.WriteLine("Select one of the following options:");
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("1. Again Sign In.");
                Console.WriteLine("2. Sign Up.");
                Console.WriteLine("3. Exit.");
                Console.WriteLine("--------------------------------------------------");
                Console.Write("Your option: ");
                option = Console.ReadKey().KeyChar;
                Console.Clear();
                if (option == '1')
                {
                    SignIn(users);
                }
                else if (option == '2')
                {
                    SignUp(users);
                }
                else if (option == '3')
                {
                    Environment.Exit(0);
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("Wrong option...");
                    Console.WriteLine();
                }
            }
            else
            {
                int index = 0;
                string password;
                Console.Write("Enter password: ");
                password = Console.ReadLine();
                Console.WriteLine("--------------------------------------------------");
                bool successfulLogin = false;
                for (int i = 0; i < users.Count; i++)
                {
                    if (ID == users[i].ID && password == users[i].Password)
                    {
                        successfulLogin = true;
                        index = i;
                        break;
                    }
                }
                if (successfulLogin)
                {
                    Console.Clear();
                    progObj.Header();
                    SetColor(ConsoleColor.Cyan);
                    Console.WriteLine("Sign In >");
                    Console.WriteLine("----------------");
                    Console.WriteLine();
                    Console.WriteLine();
                    Console.WriteLine("Congratulations!!!! You have successfully logged in as " + users[index].ID + " ...");
                    Console.WriteLine("------------------------------------------------------------------");
                    Console.WriteLine(); ;
                }
                else
                {

                    Console.Clear();
                    progObj.Header();
                    SetColor(ConsoleColor.Cyan);
                    Console.WriteLine("Sign In >");
                    Console.WriteLine("----------------");
                    Console.WriteLine();
                    Console.WriteLine();
                    char option;
                    Console.WriteLine("Incorrect password...");
                    Console.WriteLine();
                    Console.WriteLine("Select one of the following options:");
                    Console.WriteLine("--------------------------------------------------");
                    Console.WriteLine("1. Again Sign In.");
                    Console.WriteLine("2. Sign Up.");
                    Console.WriteLine("3. Exit.");
                    Console.WriteLine("--------------------------------------------------");
                    Console.Write("Your option: ");
                    option = Console.ReadKey().KeyChar;
                    Console.Clear();
                    if (option == '1')
                    {
                        SignIn(users);
                    }
                    else if (option == '2')
                    {
                        SignUp(users);
                    }
                    else if (option == '3')
                    {
                        Environment.Exit(0);
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Wrong option...");
                        Console.WriteLine();
                    }
                }
            }
        }


        public void ReadStudentData(List<User> users)
        {
            if (File.Exists("StudentFile.txt"))
            {
                string record;
                using (StreamReader studentFile = new StreamReader("StudentFile.txt"))
                {
                    while ((record = studentFile.ReadLine()) != null)
                    {
                        User student = new User(
                            progObj.getField(record, 1),
                            progObj.getField(record, 2)
                        );
                        users.Add(student);
                    }
                }
            }
        }

        
        public void SignUp(List<User> users)
        {
            bool isValid = true;
            User newUser = new User();
            Console.Clear();
            progObj.Header();
            SetColor(ConsoleColor.Cyan);
            Console.WriteLine("Sign Up >");
            Console.WriteLine("----------------");
            Console.WriteLine();
            Console.Write("Choose your ID: ");
            newUser.ID = Console.ReadLine();
            Console.WriteLine("--------------------------------------------------");
            for (int i = 0; i < users.Count; i++)
            {
                if (newUser.ID == users[i].ID)
                {
                    Console.WriteLine("This ID already exists..Choose another one...");
                    isValid = false;
                    break;
                }
            }
            if (!progObj.checkValidity(newUser.ID))
            {
                Console.WriteLine("This ID is not proper...");
                Console.WriteLine("Try again...");
                Console.WriteLine();
                isValid = false;
            }
            if (!isValid)
            {
                char option;
                Console.WriteLine("Select one of the following options:");
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("1. Again Sign Up.");
                Console.WriteLine("2. Exit.");
                Console.WriteLine("--------------------------------------------------");
                Console.Write("Your option: ");
                option = Console.ReadKey().KeyChar;
                if (option == '1')
                {
                    Console.Clear();
                    SignUp(users);
                }
                else
                {
                    Environment.Exit(0);
                }
            }
            else
            {
                Console.Write("Choose your password: ");
                newUser.Password = Console.ReadLine();
                Console.WriteLine("--------------------------------------------------");
                bool result = checkPassword(newUser.Password);
                for (int i = 0; i < users.Count; i++)
                {
                    if (newUser.Password == users[i].Password)
                    {
                        Console.WriteLine("This Password already exists..Choose another one...");
                        Console.WriteLine("Select one of the following options:");
                        Console.WriteLine("--------------------------------------------------");
                        Console.WriteLine("1. Again Sign Up.");
                        Console.WriteLine("2. Exit.");
                        Console.WriteLine("--------------------------------------------------");
                        Console.Write("Your option: ");
                        char option = Console.ReadKey().KeyChar;
                        if (option == '1')
                        {
                            Console.Clear();
                            SignUp(users);
                        }
                        else
                        {
                            Environment.Exit(0);
                        }
                        break;
                    }
                }
                if (result == true)
                {
                    Console.Clear();
                    progObj.Header();
                    SetColor(ConsoleColor.Cyan);
                    Console.WriteLine("Sign Up >");
                    Console.WriteLine("----------------");
                    Console.WriteLine();
                    Console.WriteLine("Strong password!!!!Successfully registered...");
                    users.Add(newUser);
                    StreamWriter file = new StreamWriter("StudentFile.txt", true);
                    file.WriteLine(newUser.ID + "," + newUser.Password);
                    file.Flush();
                    file.Close();
                    char option;
                    Console.WriteLine("Select one of the following options:");
                    Console.WriteLine("--------------------------------------------------");
                    Console.WriteLine("1.  Sign In.");
                    Console.WriteLine("2.  Exit.");
                    Console.WriteLine("--------------------------------------------------");
                    Console.Write("Your option: ");
                    option = Console.ReadKey().KeyChar;
                    Console.Clear();
                    if (option == '1')
                    {
                        SignIn(users);
                    }
                    else if (option == '2')
                    {
                        Environment.Exit(0);
                    }
                }
                else
                {
                    Console.Clear();
                    progObj.Header();
                    SetColor(ConsoleColor.Cyan);
                    Console.WriteLine("Sign Up >");
                    Console.WriteLine("----------------");
                    Console.WriteLine();
                    Console.WriteLine("Password is not strong...");
                    Console.WriteLine("Select one of the following options:");
                    Console.WriteLine("--------------------------------------------------");
                    Console.WriteLine("1. Again Sign Up.");
                    Console.WriteLine("2. Exit.");
                    Console.WriteLine("--------------------------------------------------");
                    Console.Write("Your option: ");
                    char option = Console.ReadKey().KeyChar;
                    if (option == '1')
                    {
                        Console.Clear();
                        SignUp(users);
                    }
                    else
                    {
                        Environment.Exit(0);
                    }
                }
            }

        }
        
        public bool checkPassword(string StudentPass)
        {
            bool hasDigit = false;
            bool hasAlphabet = false;
            bool hasCharacter = false;
            for (int i = 0; i < StudentPass.Length; i++)
            {
                if (StudentPass[i] >= '0' && StudentPass[i] <= '9')
                {
                    hasDigit = true;
                }
                if ((StudentPass[i] >= 'A' && StudentPass[i] <= 'Z') || (StudentPass[i] >= 'a' && StudentPass[i] <= 'z'))
                {
                    hasAlphabet = true;
                }
                if (StudentPass[i] == '/' || StudentPass[i] == '_' || StudentPass[i] == '.' || StudentPass[i] == '@' || StudentPass[i] == '*' || StudentPass[i] == '+' || StudentPass[i] == '-' || StudentPass[i] == '&' || StudentPass[i] == '^' || StudentPass[i] == '!' || StudentPass[i] == '%' || StudentPass[i] == '#' || StudentPass[i] == ';' || StudentPass[i] == '>' || StudentPass[i] == '<')
                {
                    hasCharacter = true;
                }
            }
            return (hasDigit && hasAlphabet && hasCharacter);
        }

    }
}


