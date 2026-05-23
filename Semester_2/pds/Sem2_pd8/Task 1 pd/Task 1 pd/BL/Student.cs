using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1_pd
{
    internal class Student:Person
    {
        private string program;
        private int year;
        private double fee=0;

       
        public Student() { }

        public void setProgram(string program)
        {
            this.program = program;
        }
        public string getProgram()
        {
            return this.program;
        }
        public void setYear(int year)
        {
            this.year = year;
        }
        public int getYear()
        {
            return this.year;
        }

        public void setFee(double fee)
        {
            this.fee = fee;
        }
        public double getFee()
        {
            return this.fee;
        }
        public new string toString()
        {
            string data = base.toString();
            return (data + "\nProgram: " + this.program + "\nYear: " + this.year + "\nFee: " + this.fee).ToString();
        }
    }
}
