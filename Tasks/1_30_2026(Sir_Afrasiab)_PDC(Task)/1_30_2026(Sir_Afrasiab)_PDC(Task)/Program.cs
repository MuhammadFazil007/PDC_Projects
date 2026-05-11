using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _1_30_2026_Sir_Afrasiab__PDC_Task_
{
    internal class Program
    {
        static CountdownEvent cde = new CountdownEvent(1);
        static void doLargeWork(Object obj)
        {
            for (int i = 0; i < 1000; i++)
            {
                Thread thread = Thread.CurrentThread;
                Console.WriteLine($" {thread.ManagedThreadId}" +
                    $"- is Background:{thread.IsBackground}" + 
                    $"- Thread Priority: {thread.Priority}" + 
                    $"- Value : {obj} - {i}  ");
            }
            cde.Signal();
        }
        static void Main(string[] args)
        {
            ThreadPool.QueueUserWorkItem(doLargeWork , "This Is Value");
            cde.Wait();
            Console.WriteLine("Main Is Ended");

        }
    }
}
