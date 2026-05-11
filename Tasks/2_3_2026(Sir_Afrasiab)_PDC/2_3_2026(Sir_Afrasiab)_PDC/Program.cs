using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Xml.Serialization;

namespace _2_3_2026_Sir_Afrasiab__PDC
{
    internal class Program
    {
        static object key = new object();
        static int[] data = new int[] { 11, 23, 32, 55, 23, 22, 65, 23, 87, 22, 12, 98, 45, 76, 34, 77, 34, 90, 65, 39, 71, 46, 72 };
        static Queue<int> queue = new Queue<int>();
        static int capacity = 4;

        //static void doSignal()
        //{
        //    lock (key)
        //    {
        //        Console.WriteLine(" Waiting for signal Generator");
        //        Thread.Sleep(2000);
        //        Console.WriteLine(" Signal Generated");
        //        Monitor.Pulse(key);
        //    }
        //}
        //static void signalReceiver()
        //{
        //    lock (key)
        //    {
        //        Console.WriteLine("Waiting for signal");
        //        Monitor.Wait(key);
        //        Console.WriteLine(" Signal Received");
        //    } 

        //}
        static void producer()
        {
            for(int i = 0; i < data.Length; i++)
            {
                lock(key)
                {
                    while(queue.Count == capacity)
                    {
                        Monitor.Wait(key);
                    }
                }
                queue.Enqueue(data[i]);
                if(queue.Count == capacity)
                {
                    Console.WriteLine(" Queue is filled , Signal to Consumer");
                }
            }
        }
        static void consumer()
        {
            for(int i =0; i < data.Length; i ++)
            {
                lock(key)
                {
                    while(queue.Count == 0)
                    {
                        Monitor.Wait(key);
                    }
                    Console.WriteLine($" Consumed: {queue.Dequeue()}");
                    if(queue.Count == 0)
                    {
                        Console.WriteLine("Queue is Empty, Signal to Producer");
                        Monitor.Pulse(key);
                    }
                }
                Thread.Sleep(100);
            }
        }
        static void Main(string[] args)
        {
            Task t1 = Task.Run(() => consumer());
            Task t2 = Task.Run(() => producer());
            Task.WaitAll(t1, t2);
            Console.WriteLine(" Main is ending......");

        }
    }
}
