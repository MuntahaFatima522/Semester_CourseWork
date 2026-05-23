using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1
{
    internal class GradedCourse
    {
        private string courseName;
        private int grade;

        public GradedCourse(string courseName, int grade)
        {
            this.courseName = courseName;
            this.grade = grade;
        }

        public string getCourseName()
        {
            return courseName;
        }

        public int getGrade()
        {
            return grade;
        }

        public void setCourseName(string courseName)
        {
            this.courseName = courseName;
        }

        public void setGrade(int grade)
        {
            this.grade = grade;
        }

        public bool isPassed()
        {
            return (this.grade >=2);
        }

    }
}
