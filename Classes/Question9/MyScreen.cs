using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NET_7_Adv01.Classes.Question9
{
    internal class MyScreen<T> where T : new()
    {
        public T word { get; set; }

        public MyScreen()
        {
            word = new T();
        }

        public MyScreen(T word)
        {
            this.word = word;
        }

        public void Display()
        {
            Console.WriteLine(word);
        }

        public override string ToString()
        {
            return $"{word}";
        }
    }
}
