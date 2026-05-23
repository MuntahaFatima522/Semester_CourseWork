using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1
{
    internal class AbsoluteGradedCourse
    {
        private string courseName;
        private int marks;
        private string grade;

        public AbsoluteGradedCourse(string courseName, int marks, string grade)
        {
            this.courseName = courseName;
            this.marks = marks;
            this.grade = grade;
        }

        public string getCourseName()
        {
            return courseName;
        }

        public int getMarks()
        {
            return marks;
        }

        public string getGrade()
        {
            return grade;
        }

        public void setCourseName(string courseName)
        {
            this.courseName = courseName;
        }

        public void setMarks(int marks)
        {
            this.marks = marks;
        }

        public void setGrade(string grade)
        {
            this.grade=grade;
        }
        public bool isPassed()
        {
            return (this.grade == "A+" || this.grade == "A" || this.grade == "B" || this.grade == "C" || this.grade == "D");
        }
    }
}
