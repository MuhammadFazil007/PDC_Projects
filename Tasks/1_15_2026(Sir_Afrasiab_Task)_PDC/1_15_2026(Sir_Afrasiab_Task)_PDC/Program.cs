using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace _1_15_2026_Sir_Afrasiab_Task__PDC
{
    internal class Program
    {
        // I'm Defining Delegate Here
        delegate int TakeInteger(int value);

        // Here I'm Defining a Method
        static int Value(int num)
        {
            return num ;
        }
        static int Double(int num)
        {
            return num * 2;
        }

        // Function: Apply delegate to list
        static void ApplyToList(List<int> numbers, TakeInteger operation)
        {
            Console.WriteLine("Results:");
            for (int i = 0; i < numbers.Count; i++)
            {
                //int result = operation(numbers[i]);
                Console.WriteLine($"{numbers[i]}");
            }
        }

        static void Main(string[] args)
        {
            // Create list
            List<int> myNumbers = new List<int>() { 2, 3, 4, 5 };

            // Test 1: Square
            Console.WriteLine("===== Printed Array =====");
            ApplyToList(myNumbers,Value);

                      





        }
    }
}
