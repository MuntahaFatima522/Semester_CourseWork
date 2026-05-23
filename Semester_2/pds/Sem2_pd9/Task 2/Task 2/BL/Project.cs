using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2.BL
{
    internal class Project
    {
        private string name;
        private List<Course> courses;

        public Project(string name)
        {
            this.name = name;
            this.courses = new List<Course>();
        }
        public void AddCourse(Course course)
        {
            this.courses.Add(course);
        }

        public List<Course> GetCourses()
        {
            return this.courses;
        }

       
    }
}
