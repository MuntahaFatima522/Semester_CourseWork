using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem1
{
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Angle longitude = new Angle(17, 31.5, 'S');
            Angle latitude = new Angle(149, 34.5, 'W');
            Ship s1 = new Ship("123TG", latitude, longitude);
            List<Ship> ships = new List<Ship>() { s1 };
            Menu(ships);
        }

        static void Menu(List<Ship> ships)
        {
            int option;
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("OCEAN NAVIGATION MAGNITUDE  >> ");
            Console.WriteLine("-------------------------------");
            Console.WriteLine("Choose one of the following options: ");
            Console.WriteLine("1. Add ship. ");
            Console.WriteLine("2. View ship position. ");
            Console.WriteLine("3. View ship serial number. ");
            Console.WriteLine("4. Change ship position. ");
            Console.WriteLine("5. Exit. ");
            Console.Write("Your option: ");
            option = int.Parse(Console.ReadLine());
            Ship s = new Ship();
            if (option == 1)
            {
                AddShip(ships);
                Menu(ships);
            }
            else if (option == 2)
            {
                s.ViewPosition(ships);
                Menu(ships);
            }
            else if(option==3)
            {
                s.ViewShip(ships);
                Menu(ships);
            }
            else if(option==4)
            {
                s.ChangeDirection(ships);
                Menu(ships);
            }
            else if(option==5)
            {
                Environment.Exit(0);
            }
        }
        static void AddShip(List<Ship> ships)
        {
            Ship s = new Ship();
            Console.WriteLine("Enter Ship Number: ");
            s.serialNumber = Console.ReadLine();
            Console.WriteLine("Enter Longitude: ");
            Console.WriteLine("Enter Longitude Degrees: ");
            s.longitude.degrees = float.Parse(Console.ReadLine());
            Console.WriteLine("Enter Longitude Minutes: ");
            s.longitude.minutes = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter Longitude Direction: ");
            s.longitude.direction = char.Parse(Console.ReadLine());
            Console.WriteLine("Enter Latitude: ");
            Console.WriteLine("Enter Latitude Degrees: ");
            s.latitude.degrees = float.Parse(Console.ReadLine());
            Console.WriteLine("Enter Latitude Minutes: ");
            s.latitude.minutes = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter Latitude Direction: ");
            s.latitude.direction = char.Parse(Console.ReadLine());
            ships.Add(s);
        }

      
    }
}
