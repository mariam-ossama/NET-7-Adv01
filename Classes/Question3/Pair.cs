using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NET_7_Adv01.Classes.Question3
{
    internal class Pair<T1, T2>
    {
        public T1 Key { get; set; }
        public T2 Value { get; set; }

        public Pair(T1 key, T2 value)
        {
            Key = key;
            Value = value;
        }
        public override string ToString()
        {
            return $"Key: {Key}, Value: {Value}";
        }
    }
}
