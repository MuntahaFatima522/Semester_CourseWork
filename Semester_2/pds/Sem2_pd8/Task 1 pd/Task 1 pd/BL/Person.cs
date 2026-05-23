using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1_pd
{
    internal class Person
    {
        protected string name;
        protected string address;

        public Person() { }
        public Person(string name, string address)
        {
            this.name = name;
            this.address = address;
        }

        public string getName()
        {
            return this.name;
        }
        public string getAddress()
        {
            return this.address;
        }
        public void setName(string name)
        {
            this.name = name;
        }
        public void setAddress(string address)
        {
            this.address = address;
        }
        public string toString() 
        {
            return ("Name : " +this.name +"\nAddress: "+ this.address).ToString();
        }
    }
}
