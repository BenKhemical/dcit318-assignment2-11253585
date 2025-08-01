using System;

namespace Assignment2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Inheritance and Method Overriding ===");
            InheritanceDemo.Run();

            Console.WriteLine("\n=== Abstract Classes and Methods ===");
            AbstractDemo.Run();

            Console.WriteLine("\n=== Interfaces ===");
            InterfaceDemo.Run();
        }
    }
}

