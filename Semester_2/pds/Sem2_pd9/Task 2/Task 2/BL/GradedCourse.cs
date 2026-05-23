using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2.BL
{
    internal class GradedCourse:Course
    {
        private int grade;

        public GradedCourse(string courseName, int grade) : base(courseName)
        {
            this.grade = grade;
        }

        public int getGrade()
        {
            return grade;
        }

        public void setGrade(int grade)
        {
            this.grade = grade;
        }

        public override bool  isPassed()
        {
            return (this.grade >= 2);
        }
    }
}
