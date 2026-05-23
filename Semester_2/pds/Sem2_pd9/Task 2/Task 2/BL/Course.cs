using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2.BL
{
    internal class Course
    {
        protected string courseName;

        public Course(string courseName)
        {
            this.courseName = courseName;
        }

        public string getName()
        {
            return this.courseName;
        }
        public void setName(string name)
        {
            this.courseName = name;
        }
        public virtual bool isPassed()
        {
            return false;
        }
    }
}
