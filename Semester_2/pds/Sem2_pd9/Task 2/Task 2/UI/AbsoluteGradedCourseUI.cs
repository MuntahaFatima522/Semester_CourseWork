using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_2.BL;

namespace Task_2.UI
{
    internal class AbsoluteGradedCourseUI
    {
        public static AbsoluteGradedCourse TakeInputToAddAbsoluteGradeCourse()
        {
            string courseName=CourseUI.TakeInputToAddCourse();
            Console.Write("Enter marks: ");
            int marks = int.Parse(Console.ReadLine());
            Console.Write("Enter grade: ");
            string grade = Console.ReadLine();
            AbsoluteGradedCourse a = new AbsoluteGradedCourse(courseName, marks, grade);
            return a;
        }
    }
}
