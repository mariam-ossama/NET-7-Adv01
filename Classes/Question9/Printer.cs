using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NET_7_Adv01.Classes.Question9
{
    internal class Printer<T> where T : new()
    {
        public T word { get; set; }

        public Printer()
        {
            word = new T();
        }

        public void Print()
        {
            Console.WriteLine(word);
        }
    }
}
