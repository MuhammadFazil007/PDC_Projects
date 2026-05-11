using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2_13_2026_Sir_Afrasiab__PDC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Task task1 = Task.Factory.StartNew(() => 
            {

                Console.WriteLine("Parent Task Started");
                Task t1 = Task.Factory.StartNew(() =>
                {
                    Console.WriteLine(" Child Task Started");
                    for(int i = 0; i < 100; i++)
                    {
                    Console.WriteLine(i);
                    }

                } , TaskCreationOptions.AttachedToParent);
                Task t2 = t1.ContinueWith((prev) =>
                {
                    Console.WriteLine(" Child Task Started");
                    for (int i = 0; i < 100; i++)
                    {
                        Console.WriteLine($"t2{i}");
                    }

                },TaskContinuationOptions.AttachedToParent);
                //t1.Wait();
                Console.WriteLine(" Parent Task Completed");
            
            });

            task1.Wait();
        }
    }
}
