using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace _2_23_2026_Sir_Afrasiab__PDC
{
    internal class Program
    {
        static int number = 0;
        static object k = new object();
        static void incrementMe()
        {
            Monitor.Enter(k);
            try
            {
                number ++;
                if (number % 2 == 0)
                {
                    number+=2;
                 
                }
                else
                {
                    number += 3;

                }


                
            }
            finally
            {
                Monitor.Exit(k);
            }


            //Interlocked.Increment(ref number);
        }
        static void Main(string[] args)
        {
            Task t1 = Task.Run(() =>
            {
                for(int i = 0; i < 100_000; i++)
                {
                    incrementMe();
                }

            });
            Task t2 = Task.Run(() =>
            {
                for(int i =0; i < 50_000; i++)
                {
                    incrementMe();
                }

            });
            Task.WaitAll(t1 , t2);
            Console.WriteLine($" Number is {number}");
              
        }
    }
}
