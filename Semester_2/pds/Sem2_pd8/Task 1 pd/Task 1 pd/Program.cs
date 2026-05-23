using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task_1_pd.DL;
using Task_1_pd.UI;

namespace Task_1_pd
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                int op = ConsoleUtility.Menu();
                if (op == 1)
                {
                    Person p = PersonUI.TakeInputOfPerson();
                    Student s=StudentUI.TakeInputToAddStudentData(p);
                    StudentCRUD.AddStudent(s);
                }
                else if (op == 2)
                {
                    Person p = PersonUI.TakeInputOfPerson();
                    Staff s = StaffUI.TakeInputToAddStaffData(p);
                    StaffCRUD.AddStaff(s);
                }
                else if (op == 3)
                {
                    List<Student> sList=StudentCRUD.GetStudentList();
                    StudentUI.DisplayStudents(sList);
                }
                else if (op == 4)
                {
                    List<Staff> sList = StaffCRUD.GetStaffList();
                    StaffUI.DisplayStaff(sList);
                }
                else if (op == 5) 
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Wrong Option..");
                }
            }
        }
    }
}
