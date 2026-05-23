using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1.UI
{
    internal class ProjectUI
    {
        public static Project TakeInputToAddProject()
        {
            Console.Write("Enter Project Name: ");
            string name=Console.ReadLine();
            Console.WriteLine("Course 1: ");
            AbsoluteGradedCourse a1 = AbsoluteGradedCourseUI.TakeInputToAddAbsoluteGradeCourse();
            Console.WriteLine("Course 2: ");
            AbsoluteGradedCourse a2 = AbsoluteGradedCourseUI.TakeInputToAddAbsoluteGradeCourse();
            Console.WriteLine("Course 3: ");
            GradedCourse g1 =GradedCourseUI.TakeInputToAddGradedCourse();
            Console.WriteLine("Course 4: ");
            GradedCourse g2 =GradedCourseUI.TakeInputToAddGradedCourse();
            Project p=new Project(name,a1, a2, g1,g2);
            return p;
        }

        public static void Pass()
        {
            Console.WriteLine("You are pass...");
            Console.ReadKey();
        }
        public static void Fail()
        {
            Console.WriteLine("You are fail...");
            Console.ReadKey();
        }
    }
}
