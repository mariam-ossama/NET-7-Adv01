using System.ComponentModel;
using NET_7_Adv01.Classes;
using NET_7_Adv01.Classes.Question10;
using NET_7_Adv01.Classes.Question11;
using NET_7_Adv01.Classes.Question12;
using NET_7_Adv01.Classes.Question14;
using NET_7_Adv01.Classes.Question18;
using NET_7_Adv01.Classes.Question19;
using NET_7_Adv01.Classes.Question20;
using NET_7_Adv01.Classes.Question3;
using NET_7_Adv01.Classes.Question4;
using NET_7_Adv01.Classes.Question6;
using NET_7_Adv01.Classes.Question7;
using NET_7_Adv01.Classes.Question8;
using NET_7_Adv01.Classes.Question9;

namespace NET_7_Adv01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            /*
             * Q1: What is a generic class? Why use generics?
             */
            // A generic class is a class that is able to work with any datatype. It uses a type parameter
            // that is replaced with actual types when you create an instance. The Type parameter T acts as 
            // a placeholder.

            // We use generics:-
            // 1 - To prevent code dublication. We can write a single class that can work with different types.
            // 2 - To prevent dealing with object type that uses boxing and unboxing which can lead to performance issues.
            // 3 - To provide type safety. The compiler can check the types at compile time and prevent type errors.
            #endregion

            #region Question 2
            /*
             * Q2: Write a generic class Container<T> with Add and Get methods.
             */
            //Container<int> intContainer = new Container<int>(5);
            //intContainer.Add(10);
            //intContainer.Add(20);
            //intContainer.Add(30);
            //Console.WriteLine($"{intContainer.GetItem(1)}\n");

            //foreach (var item in intContainer.GetAll())
            //{
            //    Console.Write($"{item} ");
            //}
            #endregion

            #region Question 3
            /*
             * Q3:What are multiple type parameters? Write Pair<TKey, TValue>.
             */
            // Multiple type parameters allow us to define a generic class that can work with more than one type.
            //Pair<int, string> pair = new(1, "One");
            //Console.WriteLine(pair);
            //Pair<string,bool> pair2 = new("Accept", true);
            //Console.WriteLine(pair2);
            #endregion

            #region Question 4
            /*
             * Q4: What is a generic method? Write Swap<T> method.
             */
            // A genering method is a method that uses the type parameter making it able to deal with different types.
            int num1 = 100, num2 = 200;
            //Console.WriteLine($"Before Swapping: num1 = {num1}, num2 = {num2}");
            //Helpers.Swap(ref num1, ref num2);
            //Console.WriteLine($"After Swapping: num1 = {num1}, num2 = {num2}");
            #endregion

            #region Question 5
            /*
             * Q5: Write a generic method FindMax<T> that finds maximum value
             */
            // wrriten in Helpers class
            //List<int> numbers = new List<int> { 10, 20, 5, 30, 15 };
            //int max1 = Helpers.FindMax(numbers);
            //Console.WriteLine(max1);
            //List<string> strings = new List<string> { "Mariam", "Roaa", "Ahmed", "abc", "123" };
            //string max2 = Helpers.FindMax(strings);
            //Console.WriteLine(max2);
            #endregion

            #region Question 6
            /*
             * Q6: What is a generic interface? Write IRepository<T>. 
             */
            // A generic interface is an interface that has type parameters. It allows us to
            // define a contract that can work with different types.
            //Phone phone1 = new Phone(1, "Samsung", 80000m, "High end");
            //Phone phone2 = new Phone(2, "Iphone", 100000m, "Apple");
            //Phone phone3 = new Phone(3, "Huawei", 80000m, "Andriod");
            //IRepository<Phone> phoneRepository = new PhoneRepository();
            //phoneRepository.Add(phone1);
            //phoneRepository.Add(phone2);
            //phoneRepository.Add(phone3);
            //List<Phone> phones = phoneRepository.GetAll();
            //foreach (var p in phones)
            //{
            //    Console.WriteLine(p);
            //}
            //Console.WriteLine();
            //Phone search = phoneRepository.GetById(3);
            //Console.WriteLine(search);
            //phoneRepository.Remove(phone2);
            //Console.WriteLine();
            //foreach (var p in phones)
            //{
            //    Console.WriteLine(p);
            //}
            #endregion

            #region Question 7
            /*
             * Q7: What is the 'struct' constraint? Write an example.
             */
            // it the contraint that restricts the type parameter to be a value type.
            //var test1 = new Test<int>(10); // fine
            //var test2 = new Test<bool>(true); // fine
            // var test3 = new Test<string>("abc");  // error
            #endregion

            #region Question 8
            /*
             * Q8: What is the 'class' constraint? Write an example.
             */
            // it the contraint that restricts the type parameter to be a reference type.
            //var person1 = new Person<string>("Mariam", 24);
            //var person2 = new Person<object>("Roaa", 19);
            // var person3 = new Person<int>("Ahmed", 30); //ERROR
            #endregion

            #region Question 9
            /*
             * Q9: What is the 'new()' constraint? Write an example.
             */
            // IT is the constraint thar restricts the type parameter to have a default or parameterless constructor.
            //var screen1 = new MyScreen<string>("Samsung"); // EROOR
            //var printer1 = new Printer<MyScreen<string>>(); // ERROR
            // since MyScreen does not have a parameterless constructor
            #endregion

            #region Question 10
            /*
             * Q10:  What is the interface constraint? Write an example.
             */
            // It is the constraint that restricts the type parameter to implement a specific interface.
            //Calculator<int> calculator1 = new Calculator<int>(10,5);
            //Console.WriteLine(calculator1.Sum());
            //Console.WriteLine(calculator1.Subtract());
            //Console.WriteLine(calculator1.Multiply());
            //Console.WriteLine(calculator1.Divide());
            //Calculator<double> calculator2 = new Calculator<double>(15.5, 7.12);
            //Console.WriteLine(calculator1.Sum());
            //Console.WriteLine(calculator1.Subtract());
            //Console.WriteLine(calculator2.Multiply());
            //Console.WriteLine(calculator2.Divide());
            #endregion

            #region Question 11
            /*
             * Q11: What is the base class constraint? Write an example.
             */
            // It is the constraint that restricts the type parameter to be or derive from a specific base class.
            //MyZoo<Dog> myZoo = new MyZoo<Dog>();
            //myZoo.FeedAnimal(new Dog());

            // Zoo<string> zoo2 = new Zoo<string>(); // ERROR since string does not derive from Animal
            #endregion

            #region Question 12
            /*
             * Q12: How do you apply multiple constraints? Write an example. 
             */
            // We can apply multiple constraints by separating them with a comma.

            //Manager<Document> manager = new Manager<Document>();
            //manager.CreateAndPrint();

            // Manager<int> m2 = new Manager<int>(); Error
            #endregion

            #region Question 13
            /*
             * Q13: What does the 'default' keyword do in generics?
             */
            // The default keyword is used to return the default value of a type parameter.
            // For reference types, it returns null.
            // For value types, it returns the default value (e.g., 0 for int, false for bool).
            #endregion

            #region Question 14
            /*
             * Q14: Write a SafeList<T> that returns default when the index is invalid.
             */
            //SafeList<int> numbers = new SafeList<int>();

            //numbers.Add(10);
            //numbers.Add(20);

            //Console.WriteLine(numbers.Get(1));
            //Console.WriteLine(numbers.Get(5)); // prints default
            #endregion

            #region Question 15
            /*
             * Q15: What is covariance? Explain the 'out' keyword.
             */
            // The covariance allows us to use the derived types where the base types are expected.
            // for short -> base class reference can point to derived class object.
            // The out => keyword is used to declare a type parameter as covariant.
            //            It allows us to use a more derived type than the one specified by the type parameter.
            #endregion

            #region Question 16
            /*
             * Q16: What is contravariance? Explain the 'in' keyword.
             */
            // The contravariance allows us to use the base types where the derived types are expected.
            // for short => derived class reference can point to base class object.
            //              The in keyword is used to declare a type parameter as contravariant.

            #endregion

            #region Question 17
            /*
             * Q17: What is the difference between covariance and contravariance?
             */
            // Covariance allows using a more derived type for return values,
            // while contravariance allows using a more general type for parameters.
            #endregion

            #region Question 18
            /*
             * Q18: How do static members work in generic types?
             */
            // Static members in generic types are shared across all instances of the same closed constructed type.
            // This means that if you have a generic class with a static member, that
            // member will be shared among all instances of that specific type. However,
            // static members are not shared across different closed constructed types.

            //Counter<int>.count++;
            //Counter<int>.count++;
            //Console.WriteLine($"Counter<int>.count: {Counter<int>.count}");
            //Counter<string>.count++;
            //Console.WriteLine($"Counter<string>.count: {Counter<string>.count}");
            #endregion

            #region Question 19
            /*
             * Q19: How can you inherit from a generic class?
             */
            // A generic class can be inherited either by specifying a concrete type
            // or by passing the type parameter to the derived class.
            //Derived<int> d = new Derived<int>();
            //d.Value = 10; // works fine
            //Console.WriteLine(d.Value);
            #endregion

            #region Question 20
            /*
             * Q20: Complete Exercise - Create a generic Cache<TKey, TValue>with Add, Get,
             *      Remove, Contains, and expiration support. 
             */
            //Cache<string, string> cache = new Cache<string, string>();

            //cache.Add("name", "Mariam", 5); // will expire after 5 seconds

            //Console.WriteLine(cache.Get("name"));

            //Thread.Sleep(6000); // pause for 6 seconds to let the cache expire

            //Console.WriteLine(cache.Get("name")); // null means -> expired
            #endregion
        }
    }
}
