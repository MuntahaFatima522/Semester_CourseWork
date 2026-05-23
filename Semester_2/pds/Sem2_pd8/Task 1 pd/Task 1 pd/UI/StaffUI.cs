using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1_pd.UI
{
    internal class StaffUI
    {
        public static Staff TakeInputToAddStaffData(Person p)
        {
            Staff s = new Staff();
            s.setName(p.getName());
            s.setAddress(p.getAddress());
            Console.WriteLine("Enter school: ");
            string school = Console.ReadLine();
            s.setSchool(school);
            Console.WriteLine("Enter pay: ");
            double pay = double.Parse(Console.ReadLine());
            s.setPay(pay);
            return s;

        }

        public static void DisplayStaff(List<Staff> staffList)
        {
            foreach (Staff s in staffList)
            {
                Console.WriteLine();
                Console.WriteLine(s.toString());
            }

        }
    }
}
