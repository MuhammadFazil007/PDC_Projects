using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;



namespace MidsPractices
{
    internal class Program
    {
        // Delegate Practice 


        //// Delegate Definition
        //delegate void workOnTwoInt(int x, int y);
        //// Method1: Calculate Sum
        //static void sum(int val1, int val2)
        //{
        //    Console.WriteLine($"Sum::{val1 + val2}");
        //}
        //// Method 2: Calculate Double
        //static void doubleMe(int v)
        //{
        //    Console.WriteLine($"Double::{v * 2}");
        //}
        //// Method 3: Calculate Difference
        //static void diff(int v1, int v2)
        //{
        //    Console.WriteLine($"Difference::{v1 - v2}");
        //}
        //// Method 3: Calculate Multiplication
        //static void mul(int v1, int v2)
        //{
        //    Console.WriteLine($"Multiplication::{v1 * v2}");
        //}

        //// Generic Method That Processes Lists Using Any Operation
        //static void performOnList(List<int> first, List<int> second, workOnTwoInt operation)
        //{
        //    for (int i = 0; i < first.Count; i++)
        //    {
        //        operation(first[i], second[i]);
        //    }
        //}

        //static void Main(string[] args)
        //{

        //    // ===== SECTION 1: Process Lists with Delegate =====
        //    Console.WriteLine("--- Section 1: List Processing ---");
        //    List<int> first = new List<int>() { 32, 45, 31, 92 };
        //    List<int> second = new List<int>() { 24, 54, 7, 12 };

        //    Console.WriteLine("Differences:");
        //    performOnList(first, second, diff);

        //    // ===== SECTION 2: Delegate Multicast =====
        //    Console.WriteLine("\n--- Section 2: Multicast Delegates ---");
        //    sum(50, 20);  // Direct call

        //    workOnTwoInt t2 = new workOnTwoInt(sum);
        //    t2(50, 20);   // Call via delegate

        //    t2 += diff;   // Add another method to delegate chain
        //    t2 += mul;
        //    Console.WriteLine("Calling Sum Diff & Mul At Through One Delegate at Same time:");
        //    t2(100, 20);

        //    // ===== SECTION 3: User Input Processing =====
        //    Console.WriteLine("\n--- Section 3: User Input Processing ---");
        //    Console.Write("Enter a number to double: ");
        //    string input = Console.ReadLine();

        //    if (int.TryParse(input, out int intVal))
        //    {
        //        Console.WriteLine($"Original: {intVal}");
        //        Console.WriteLine($"Doubled: {intVal * 2}");
        //    }
        //    else
        //    {
        //        Console.WriteLine("Invalid input!");
        //    }



        //}



        // Thread Practice 

        //static int size = 1000;
        //static int[] hugeArray = new int[size];
        //static void doVeryHardWork()
        //{
        //    Random rnd = new Random();
        //    for (int i = 0; i < size; i++)
        //    {
        //        hugeArray[i] = rnd.Next(50, 2000);
        //        if (i % 100 == 0)
        //        {
        //            Console.WriteLine($" Processing Index {i}");
        //        }
        //        if (i % 500 == 0)
        //        {
        //            Thread.Sleep(10000);
        //        }
        //    }
        //    Console.WriteLine("Work Completed");
        //}
        //static void Main(string[] args)
        //{
        //    Thread t1 = new Thread(doVeryHardWork);
        //    Console.WriteLine($" Main Thread ID: {Thread.CurrentThread.ManagedThreadId}");
        //    Console.WriteLine($"Initial State: {t1.ThreadState}");
        //    t1.Start();
        //    for (int i = 0; i < 20; i++)
        //    {
        //        Console.WriteLine($" T1 State: {t1.ThreadState}");
        //        Thread.Sleep(100);

        //    }
        //    t1.Join();
        //    Console.WriteLine($"Final State: {t1.ThreadState}");
        //    Console.WriteLine("Main Finished!");
        //}


        // Multi Threading
        //static int size = 100000000;
        //static int no_of_threads = 4;
        //static int[] data = new int[size];

        //static int evenCount = 0;
        //static int oddCount = 0;
        //static int[] result = new int[no_of_threads];

        //// Step 1: Insertion of Data
        //static void InsertRandomNumbers()
        //{
        //    Random rand = new Random();
        //    for(int i = 0; i < size; i ++)
        //    {
        //        data[i] = rand.Next(1, 1000);
        //        if ((i + 1) % 10000000 == 0)
        //        {
        //            Console.WriteLine($" Progress: {(i + 1):N0}");
        //        }
        //    }
        //    Console.WriteLine(" Data Inserted Successfully");
        //}
        //// Step 2: Even(First Half)
        //static void CountEvenFromFirstHalf()
        //{
        //    int half = size / 2;
        //    int count = 0;
        //    for(int i =0; i < half; i ++)
        //    {
        //        if (data[i] % 2 == 0)
        //        {
        //            count++;

        //        }
        //    }
        //    evenCount = count;
        //    Console.WriteLine($" Even Count: {evenCount}");
        //}

        //// Step 3: Odd (Second Half)
        //static void CountOddSecondHalf()
        //{
        //    int half = size / 2;
        //    int count = 0;
        //    for(int i = half; i < size; i++)
        //    {
        //        if (data[i] % 2 !=0)
        //        {
        //            count++;
        //        }
        //    }
        //    oddCount = count;
        //    Console.WriteLine($" Odd Count: {oddCount}");

        //}
        //static void CountMultipleOf3(object obj)
        //{
        //    int id = (int)obj;
        //    int part = size / no_of_threads;
        //    int start = id * part;
        //    int end;
        //    if (id == no_of_threads - 1)
        //    {
        //        end = size;
        //    }
        //    else
        //    {
        //        end = start + part;
        //    }
        //    int count = 0;
        //    for(int i = start; i < end; i++)
        //    {
        //        if (data[i] % 3 == 0)
        //        {
        //            count++;
        //        }
        //    }
        //    result[id] = count;
        //    Console.WriteLine($" Thread {id} Count: {count}");
        //}
        //static void Main(string[] args)
        //{
        //    // Step1
        //    Thread t1 = new Thread(InsertRandomNumbers);
        //    t1.Start();
        //    t1.Join();

        //    // Step 2
        //    Thread evenThread = new Thread(CountEvenFromFirstHalf);
        //    Thread oddThread = new Thread(CountOddSecondHalf);

        //    evenThread.Start();
        //    oddThread.Start();

        //    evenThread.Join();
        //    oddThread.Join();

        //    // Step 3
        //    Thread[] threads = new Thread[no_of_threads];
        //    for(int i = 0; i < no_of_threads; i++)
        //    {
        //        threads[i] = new Thread(CountMultipleOf3);
        //        threads[i].Start();

        //    }
        //    for (int i = 0; i < no_of_threads; i++)
        //    {
        //        threads[i].Join();
        //    }
        //    int multiple_of_3 = 0;
        //    for(int i = 0; i < no_of_threads; i++)
        //    {
        //        multiple_of_3 += result[i];
        //    }
        //    Console.WriteLine($"Total Multiples of 3: {multiple_of_3}");
        //    Console.WriteLine("Main Finished");
        //}

        // Threads
        // 1. 
        //static void PrintNumbers()
        //{
        //    for(int i = 1; i <=5; i++)
        //    {
        //        Console.WriteLine($"Thread:{i}");
        //        Thread.Sleep(500);
        //    }
        //}
        //static void Main(string[] args)
        //{
        //    Thread t1 = new Thread(PrintNumbers);
        //    t1.Start();
        //    for(int i = 1; i<=5; i++)
        //    {
        //        Console.WriteLine($"Main Thread:{i}");
        //        Thread.Sleep(500);
        //    }
        //}

        // 2.(Setting Thread Priority)
        //static void PrintNumbers()
        //{
        //    for(int i = 1; i<=10; i++)
        //    {
        //        if (i % 2 == 0)
        //        {
        //            Console.WriteLine($"Even Thread:{Thread.CurrentThread.ManagedThreadId} - {i}");
        //            Thread.Sleep(500);
        //        }
        //    }
        //}
        //static void PrintOddNumbers()
        //{
        //    for(int i = 0; i <= 10; i++)
        //    {
        //        if(i % 2 !=0)
        //        {
        //            Console.WriteLine($"Odd Thread:{Thread.CurrentThread.ManagedThreadId} - {i}");
        //        }

        //    }
        //}
        //static void Main(string[] args)
        //{
        //    Thread t1 = new Thread(PrintNumbers);
        //    Thread t2 = new Thread(PrintOddNumbers);

        //    t1.Priority = ThreadPriority.Lowest;
        //    t2.Priority = ThreadPriority.Highest;

        //    t1.Start();
        //    t2.Start(); 

        //}

        // 3. Multi-Threading

        //static void PrintNumbers(object obj)
        //{
        //    int id = (int)obj;
        //    for (int i = 1; i <= 5; i++)
        //    {
        //        Console.WriteLine($"Thread {id}:{i}");
        //        Thread.Sleep(500);
        //    }
        //}
        //static void Main(string[] args)
        //{
        //    Thread t1 = new Thread(PrintNumbers);
        //    Thread t2 = new Thread(PrintNumbers);

        //    t1.Start(1);
        //    t2.Start(2);
        //}


        













    }
}
