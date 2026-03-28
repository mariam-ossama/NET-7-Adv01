using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NET_7_Adv01.Classes.Question11
{
    internal class MyZoo<T> where T : Animal
    {
        public void FeedAnimal(T animal)
        {
            Console.WriteLine($"Feeding {animal.Name}...");
            animal.Eat();
        }
    }
}
