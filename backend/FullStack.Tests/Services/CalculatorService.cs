using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullStack.Tests.Services
{
    public class CalculatorService
    {
        public int Add(int a, int b)
        {
            if (a < 0 || b < 0)
                throw new ArgumentException("Negative numbers not allowed");

            return a + b;
        }
    }
}
