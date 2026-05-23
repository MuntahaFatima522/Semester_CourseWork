using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1_pd
{
    internal class Staff: Person
    {
        private string school;
        private double pay=0;

        public Staff() { }

        public Staff(string school, double pay)
        {
            this.school = school;
            this.pay = pay;
        }
    
        public void setSchool(string school)
        {
            this.school = school;
        }
        public string getSchool()
        {
            return this.school;
        }

        public void setPay(double pay)
        {
            this.pay = pay;
        }
        public double getPay()
        {
            return this.pay;
        }
        public new string toString()
        {
            string data=base.toString();
            return (data+ "\nSchool: "+ this.school+ "\nPay: "+ this.pay).ToString();
        }
    }
}
