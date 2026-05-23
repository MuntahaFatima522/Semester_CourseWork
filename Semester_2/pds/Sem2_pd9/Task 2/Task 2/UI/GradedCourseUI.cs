using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_2.BL;

namespace Task_2.UI
{
    internal class GradedCourseUI
    {
        public static GradedCourse TakeInputToAddGradedCourse()
        {
            string courseName = CourseUI.TakeInputToAddCourse();
            Console.Write("Enter grade(12,10,7,4,2,0,-3): ");
            int grade = int.Parse(Console.ReadLine());
            GradedCourse g = new GradedCourse(courseName, grade);
            return g;
        }

    }
}
