using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1
{
    internal class Project
    {
        private string name;
        private AbsoluteGradedCourse AG1;
        private AbsoluteGradedCourse AG2;
        private GradedCourse G1;
        private GradedCourse G2;

        public Project(string name,AbsoluteGradedCourse aG1, AbsoluteGradedCourse aG2, GradedCourse g1, GradedCourse g2)
        {
            this.name = name;
            AG1 = aG1;
            AG2 = aG2;
            G1 = g1;
            G2 = g2;
        }

        public bool isPassed()
        {
            int passedCount = 0;
            if (AG1.isPassed())
            { 
                passedCount++;
            }
            if (AG2.isPassed())
            {
                passedCount++;
            }
            if (G1.isPassed())
            {
                passedCount++;
            }
            if (G2.isPassed())
            {
                passedCount++;
            }

            return passedCount >= 3;
        }
    }
}
