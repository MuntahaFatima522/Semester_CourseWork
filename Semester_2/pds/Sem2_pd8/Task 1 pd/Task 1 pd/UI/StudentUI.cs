using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1_pd.UI
{
    internal class StudentUI
    {
        public static Student TakeInputToAddStudentData(Person p)
        {
            Student s = new Student();
            s.setName(p.getName());
            s.setAddress(p.getAddress());
            Console.WriteLine("Enter program: ");
            string program = Console.ReadLine();
            s.setProgram(program);
            Console.WriteLine("Enter year: ");
            int year = int.Parse(Console.ReadLine());
            s.setYear(year);
            Console.WriteLine("Enter fee: ");
            double fee = double.Parse(Console.ReadLine());
            s.setFee(fee);
            return s;

        }

        public static void DisplayStudents(List<Student> studentsList)
        {
            foreach (Student s in studentsList)
            {
                Console.WriteLine();
                Console.WriteLine(s.toString());
            }

        }
    }
}
