using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace _1_14_2026_Sir_Ali_Sir_Afrasiab__PDC
{
    internal class Program
    {
        // Delegate Definition
        delegate void workOnTwoInt(int x, int y);
        // Method1: Calculate Sum
        static void sum(int val1, int val2)
        {
            Console.WriteLine($"Sum::{val1 + val2}");
        }
        // Method 2: Calculate Double
        static void doubleMe(int v)
        {
            Console.WriteLine($"Double::{v * 2}");
        }
        // Method 3: Calculate Difference
        static void diff(int v1, int v2)
        {
            Console.WriteLine($"Difference::{v1 - v2}");
        }
        // Method 3: Calculate Multiplication
        static void mul(int v1, int v2)
        {
            Console.WriteLine($"Multiplication::{v1 * v2}");
        }

        // Generic Method That Processes Lists Using Any Operation
        static void performOnList(List<int> first, List<int> second, workOnTwoInt operation)
        {
            for(int i =0; i < first.Count; i++)
            {
                operation(first[i], second[i]);
            }
        }
        
        static void Main(string[] args)
        {

            // ===== SECTION 1: Process Lists with Delegate =====
            Console.WriteLine("--- Section 1: List Processing ---");
            List<int> first = new List<int>() { 32, 45, 31, 92 };
            List<int> second = new List<int>() { 24, 54, 7, 12 };

            Console.WriteLine("Differences:");
            performOnList(first, second, diff);

            // ===== SECTION 2: Delegate Multicast =====
            Console.WriteLine("\n--- Section 2: Multicast Delegates ---");
            sum(50, 20);  // Direct call

            workOnTwoInt t2 = new workOnTwoInt(sum);
            t2(50, 20);   // Call via delegate

            t2 += diff;   // Add another method to delegate chain
            t2 += mul;
            Console.WriteLine("Calling Sum Diff & Mul At Through One Delegate at Same time:");
            t2(100, 20);

            // ===== SECTION 3: User Input Processing =====
            Console.WriteLine("\n--- Section 3: User Input Processing ---");
            Console.Write("Enter a number to double: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int intVal))
            {
                Console.WriteLine($"Original: {intVal}");
                Console.WriteLine($"Doubled: {intVal * 2}");
            }
            else
            {
                Console.WriteLine("Invalid input!");
            }
            


        }
    }
}
