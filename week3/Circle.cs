using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp.week3
{
    internal class Circle
    {
        public const double PI = 3.14;

        public static double CalculateArea(double radius)
        {
            return PI * radius * radius;
        }

        public static double CalculatePerimeter(double radius)
        {
            return PI * 2 * radius;
        }
    }
}
