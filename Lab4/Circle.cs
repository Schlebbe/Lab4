using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal class Circle
    {
        private int _radie;

        public Circle(int radie)
        {
            _radie = radie;
        }

        public double Getarea()
        {
            return _radie * _radie * Math.PI;
        }

        public double GetCircumference()
        {
            return 2 * Math.PI * _radie;
        }

        public double GetVolume()
        {
            return (4.0 / 3.0) * Math.PI * Math.Pow(_radie, 3);
        }
    }
}
