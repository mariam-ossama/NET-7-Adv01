using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace NET_7_Adv01.Classes.Question10
{
    internal class Calculator<T> where T : INumber<T>
    {
        public Calculator(T num1, T num2)
        {
            this.num1 = num1;
            this.num2 = num2;
        }

        public T num1 { get; set; }
        public T num2 { get; set; }

        public T Sum() => this.num1 + this.num2;
        public T Subtract() => this.num1 - this.num2;
        public T Multiply() => this.num1 * this.num2;
        public T Divide() => this.num1 / this.num2;
    }
}
