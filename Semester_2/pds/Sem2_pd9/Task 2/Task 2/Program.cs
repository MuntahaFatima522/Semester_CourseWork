using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_2.BL;
using Task_2.UI;

namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int option;
            do
            {
                Console.Clear();
                int count = 0;
                Project p = ProjectUI.TakeInputToAddProject();
                List<Course> coursesList=p.GetCourses();
                foreach(Course c in coursesList)
                {
                    if (c.isPassed())
                    {
                        count++;
                    }
                }
                if(count>=3)
                {
                    ProjectUI.Pass();
                }
                else
                {
                    ProjectUI.Fail();
                }
                Console.WriteLine("Enter 1 to continue....");
                option = int.Parse(Console.ReadLine());
            }
            while (option == 1);
        }
    }
}
