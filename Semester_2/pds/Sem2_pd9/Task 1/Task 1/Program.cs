using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_1.UI;

namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int option;
            do 
            {
                Console.Clear();
                Project p = ProjectUI.TakeInputToAddProject();
                if(p.isPassed())
                {
                    ProjectUI.Pass();
                }
                else
                {
                    ProjectUI.Fail();
                }
                Console.WriteLine("Enter 1 to continue....");
                option=int.Parse(Console.ReadLine());
            }
            while (option==1);
        }
    }
}
