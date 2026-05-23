using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_2.BL;

namespace Task_2.UI
{
    internal class ProjectUI
    {
        public static Project TakeInputToAddProject()
        {
            Console.Write("Enter Project Name: ");
            string name = Console.ReadLine();
            Project p=new Project(name);
            Console.WriteLine("Course 1: ");
            AbsoluteGradedCourse a1 = AbsoluteGradedCourseUI.TakeInputToAddAbsoluteGradeCourse();
            Console.WriteLine("Course 2: ");
            AbsoluteGradedCourse a2 = AbsoluteGradedCourseUI.TakeInputToAddAbsoluteGradeCourse();
            Console.WriteLine("Course 3: ");
            GradedCourse g1 = GradedCourseUI.TakeInputToAddGradedCourse();
            Console.WriteLine("Course 4: ");
            GradedCourse g2 = GradedCourseUI.TakeInputToAddGradedCourse();
            p.AddCourse(a1);
            p.AddCourse(a2);
            p.AddCourse(g1);
            p.AddCourse(g2);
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
