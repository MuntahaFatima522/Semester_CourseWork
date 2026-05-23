using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1_pd.UI
{
    internal class ConsoleUtility
    {
        public static int Menu()
        {
            Console.WriteLine("Choose one of the following options: ");
            Console.WriteLine("1. Add Student Data. ");
            Console.WriteLine("2. Add Staff Data. ");
            Console.WriteLine("3. Display All Student Data. ");
            Console.WriteLine("4. Display All Staff Data. ");
            Console.WriteLine("5. Exit. ");
            Console.WriteLine("Your option: ");
            int op=int.Parse(Console.ReadLine());
            return op;
        }
    }
}
