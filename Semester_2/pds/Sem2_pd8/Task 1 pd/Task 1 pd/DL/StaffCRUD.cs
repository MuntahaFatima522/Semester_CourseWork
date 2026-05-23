using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1_pd.DL
{
    internal class StaffCRUD
    {
        public static List<Staff> staffLists = new List<Staff>();

        public static void AddStaff(Staff staff)
        {
            staffLists.Add(staff);  
        }

        public static List<Staff> GetStaffList()
        {
            return staffLists;
        }
    }
}
