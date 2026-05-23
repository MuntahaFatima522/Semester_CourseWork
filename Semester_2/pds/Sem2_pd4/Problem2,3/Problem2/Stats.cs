using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem2
{
    internal class Stats
    {
        public string name;
        public float damage;
        public string description;
        public float penetration;
        public float cost;
        public float heal;

        public Stats(string n,float dam,string des,float p,float c,float h)
        {
            name = n;
            damage = dam;
            description = des;
            penetration = p;
            cost = c;
            heal = h;
        }
        

        
    }
}
