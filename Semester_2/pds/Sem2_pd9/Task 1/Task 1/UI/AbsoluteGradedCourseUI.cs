using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1.UI
{
    internal class AbsoluteGradedCourseUI
    {
        public static AbsoluteGradedCourse TakeInputToAddAbsoluteGradeCourse()
        {
            Console.Write("Enter course name: ");
            string courseName = Console.ReadLine();
            Console.Write("Enter marks: ");
            int marks=int.Parse(Console.ReadLine());
            Console.Write("Enter grade: ");
            string grade = Console.ReadLine();
            AbsoluteGradedCourse a=new AbsoluteGradedCourse(courseName, marks, grade);
            return a;
        }
    }
}
