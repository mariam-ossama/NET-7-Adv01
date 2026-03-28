using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NET_7_Adv01.Classes.Question12
{
    class Manager<T> where T : class, IPrintable, new()
    {
        public T CreateAndPrint()
        {
            T obj = new T();
            obj.Print();
            return obj;
        }
    }
}
