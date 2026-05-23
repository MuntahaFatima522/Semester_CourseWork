using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1_pd.UI
{
    internal class PersonUI
    {
        public static Person TakeInputOfPerson()
        {
            Console.WriteLine("Enter name: ");
            string name = Console.ReadLine();
            Console.WriteLine("Enter address: ");
            string address = Console.ReadLine();
            Person p=new Person(name, address);
            return p;
        }
    }
}
