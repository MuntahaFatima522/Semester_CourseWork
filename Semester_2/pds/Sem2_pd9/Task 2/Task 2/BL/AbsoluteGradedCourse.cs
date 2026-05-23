using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Task_2.BL
{
    internal class AbsoluteGradedCourse:Course
    {
        private int marks;
        private string grade;

        public AbsoluteGradedCourse(string courseName, int marks, string grade) : base(courseName)
        {
            this.marks = marks;
            this.grade = grade;
        }


        public int getMarks()
        {
            return marks;
        }

        public string getGrade()
        {
            return grade;
        }
        public void setMarks(int marks)
        {
            this.marks = marks;
        }

        public void setGrade(string grade)
        {
            this.grade = grade;
        }
        public override bool isPassed()
        {
            return (this.grade == "A+" || this.grade == "A" || this.grade == "B" || this.grade == "C" || this.grade == "D");
        }
    }
}
