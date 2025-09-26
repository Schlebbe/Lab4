using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab4
{
    internal class Triangle
    {
        private int _a;
        private int _b;
        private int _c;

        public Triangle(int a, int b, int c)
        {
            _a = a;
            _b = b;
            _c = c;
        }

        public double Getarea()
        {
            return Math.Sqrt(GetCircumference() / 2.0 * (GetCircumference() / 2.0 - _a) * (GetCircumference() / 2.0 - _b) * (GetCircumference() / 2.0 - _c));
        }

        public double GetCircumference()
        {
            return (_a + _b + _c);
        }
    }
}
