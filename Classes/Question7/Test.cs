using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NET_7_Adv01.Classes.Question7
{
    internal struct Test<T> where T : struct
    {
        public T Value { get; set; }
        public Test(T value)
        {
            Value = value;
        }
    }
}
