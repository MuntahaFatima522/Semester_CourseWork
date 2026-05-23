using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_2.BL;

namespace Task_2.UI
{
    internal class CourseUI
    {
        public static string TakeInputToAddCourse()
        {
            Console.Write("Enter course name: ");
            string courseName = Console.ReadLine();
            return courseName;
        }
    }
}
