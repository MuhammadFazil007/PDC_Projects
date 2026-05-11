using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1_12_2026_Sir_Ali__PDC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<String> names = new List<String>();
            Console.WriteLine("Enter The Number of Names !");
            int count = Convert.ToInt32(Console.ReadLine());
            for(int i =0; i < count;  i++)
            {
                Console.Write($"Enter Name {i + 1}:");
                string name = Console.ReadLine();
                names.Add(name);
            }
            Console.WriteLine("\nNames in the List:");
            foreach (var name in names)
            {
                Console.WriteLine(name);
            }

            
        }
    }
}
