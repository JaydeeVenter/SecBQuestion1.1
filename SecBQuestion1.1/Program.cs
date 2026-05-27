using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecBQuestion1._1
{

    //Ansewer to section B Question 1.1
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Structure of a C# Program Demo!");
            Console.WriteLine("Enter your name:");
            string name = Console.ReadLine();
            Console.WriteLine($"Hello {name}!");

            Console.WriteLine("\n");

            Console.WriteLine("Program Structure Demonstrated:");
            Console.WriteLine("1. using System : imports functionality");
            Console.WriteLine("2. namespace : organizes code");
            Console.WriteLine("3. using class Program : container for code");
            Console.WriteLine("4. Main() : entry point of program");
            Console.WriteLine("5. Comments : explain logic and documentation");

            Console.WriteLine("\nProgram executed successfully!");
        }
    }
}
