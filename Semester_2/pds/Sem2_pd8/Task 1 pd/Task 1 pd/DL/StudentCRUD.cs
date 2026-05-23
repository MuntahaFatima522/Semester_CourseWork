using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1_pd.DL
{
    internal class StudentCRUD
    {
        public static List<Student> studentLists= new List<Student>();

        public static void AddStudent(Student student)
        {
            studentLists.Add(student); 
        }

        public static List<Student> GetStudentList()
        {
            return studentLists;
        }

    }
}
