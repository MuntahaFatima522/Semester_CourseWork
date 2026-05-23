using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problem1
{
    internal class Angle
    {
        public float degrees;
        public double minutes;
        public char direction;

        public Angle()
        {

        }
        public Angle(float d,double m,char dir)
        {
            degrees = d;
            minutes = m;
            direction = dir;
        }

       
    }
}
