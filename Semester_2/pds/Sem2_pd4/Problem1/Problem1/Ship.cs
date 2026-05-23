using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem1
{
    internal class Ship
    {
        public string serialNumber;
        public Angle longitude=new Angle();
        public Angle latitude=new Angle();

        public Ship()
        {

        }
        public Ship(string s,Angle lat,Angle lon)
        {
            serialNumber = s;
            latitude = lat;
            longitude = lon;
        }

        public void ViewPosition(List<Ship> ships)
        {
            Console.WriteLine("Enter serial number: ");
            string serNum = Console.ReadLine();
            for (int i = 0; i < ships.Count; i++)
            {
                if (serNum == ships[i].serialNumber)
                {
                    Console.WriteLine("Ship is at " + ships[i].latitude.degrees + "\u00b0" + ships[i].latitude.minutes + "' " + ships[i].latitude.direction + " and " + ships[i].longitude.degrees + "\u00b0" + ships[i].longitude.minutes + "' " + ships[i].longitude.direction);
                }
            }
        }

        public void ChangeDirection(List<Ship> ships)
        {
            Console.WriteLine("Enter serial number: ");
            string serNum = Console.ReadLine();
            int index = 0;
            for (int i = 0; i < ships.Count; i++)
            {
                if (serNum == ships[i].serialNumber)
                {
                    index = i;
                    break;
                }
            }
            Console.WriteLine("Enter Longitude: ");
            Console.WriteLine("Enter Longitude Degrees: ");
            ships[index].longitude.degrees = float.Parse(Console.ReadLine());
            Console.WriteLine("Enter Longitude Minutes: ");
            ships[index].longitude.minutes = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter Longitude Direction: ");
            ships[index].longitude.direction = char.Parse(Console.ReadLine());
            Console.WriteLine("Enter Latitude: ");
            Console.WriteLine("Enter Latitude Degrees: ");
            ships[index].latitude.degrees = float.Parse(Console.ReadLine());
            Console.WriteLine("Enter Latitude Minutes: ");
            ships[index].latitude.minutes = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter Latitude Direction: ");
            ships[index].latitude.direction = char.Parse(Console.ReadLine());
        }

        public void ViewShip(List<Ship> ships)
        {
            float longDeg, latDeg;
            double longMin, latMin;
            char longDir, latDir;
            Console.WriteLine("Enter Longitude: ");
            Console.WriteLine("Enter Longitude Degrees: ");
            longDeg = float.Parse(Console.ReadLine());
            Console.WriteLine("Enter Longitude Minutes: ");
            longMin = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter Longitude Direction: ");
            longDir = char.Parse(Console.ReadLine());
            Console.WriteLine("Enter Latitude: ");
            Console.WriteLine("Enter Latitude Degrees: ");
            latDeg = float.Parse(Console.ReadLine());
            Console.WriteLine("Enter Latitude Minutes: ");
            latMin = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter Latitude Direction: ");
            latDir= char.Parse(Console.ReadLine());
            for(int i=0;i<ships.Count;i++)
            {
                if (longDeg == ships[i].longitude.degrees && longMin == ships[i].longitude.minutes && longDir == ships[i].longitude.direction && latDeg == ships[i].latitude.degrees && latMin == ships[i].latitude.minutes && latDir == ships[i].latitude.direction)
                {
                    Console.WriteLine("Ship's serial number is " + ships[i].serialNumber);
                }
            }
        }
    }
}
