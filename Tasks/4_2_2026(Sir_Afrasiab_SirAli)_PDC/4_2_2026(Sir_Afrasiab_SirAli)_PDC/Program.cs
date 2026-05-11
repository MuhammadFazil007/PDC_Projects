using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Diagnostics;

namespace _4_2_2026_Sir_Afrasiab_SirAli__PDC
{
    internal class Program
    {
        public static void doMultiple()
        {
            for(int i = 0; i < 100_000_000; i++)
            {
                //Console.WriteLine($" 17 x {i} = {i * 17}");
                long multiply = i * 17;
            }
        }
        static void Main(string[] args)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();
            Thread t1 = new Thread(()=>
            {



            });
            t1.Start();
            t1.Join();
            sw.Stop();
            Console.WriteLine(sw.ElapsedMilliseconds);

            sw.Reset();
            sw.Start();

            //1.
            Task task1=new Task(doMultiple);
            //task1.Start();
            //task1.Wait();
            //sw.Stop();
            //
            //Console.WriteLine(sw.ElapsedMilliseconds);

            //2.
            Task task2 = Task.Run(doMultiple);
            Console.WriteLine(sw.ElapsedMilliseconds);
            ////3.
            //Task task3=Task.Factory.StartNew(doMultiple);



        }
    }
}
