using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _1_21_2026_Sir_Afrasiab_Sir_AliHassan_Task__PDC
{
    internal class Program
    {
        static int size = 100000000;
        static int[] hugeArray = new int[size];
        static void doVeryHardWork()
        {
            Random rnd = new Random();
            for (int i = 0; i < size; i++)
            {
                hugeArray[i] = rnd.Next(50, 2000);
                Console.WriteLine($"{hugeArray[i]} On Index {i}");
                if(i % 10000 == 0)
                {
                    Thread.Sleep(1000);
                }
            }
        }
        static void Main(string[] args)
        {
            Thread t1 = new Thread(doVeryHardWork);
            Console.WriteLine($" {Thread.CurrentThread.ManagedThreadId} Main: -> t1 State is {t1.ThreadState}");
            // CurrentThread.ManagedThreadID = Thread ko kya ID Mili....Is Case Mein (Main Thread) -> ID
            // Thread State = Is Mein Thread Kee States Hotii Hen, Yani ABhi run hoty hue thread kee state kya hy
            t1.Start();
            for(int i = 0; i < 50; i++)
            {
                Console.WriteLine($"t1 state is {t1.ThreadState}");
                Thread.Sleep(200);
            }
            Console.WriteLine($" 't1' State is {t1.ThreadState} ");

        }
    }
}
