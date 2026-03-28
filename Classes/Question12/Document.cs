using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NET_7_Adv01.Classes.Question12
{
    internal class Document : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Printing document...");
        }

    }
}
