using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _1_28_2026_Sir_Afrasiab__PDC_TASK_
{
    internal class Program
    {
        static int size = 100000000;
        static int no_of_threads = 4;
        static int[] data = new int[size];
        static int[] result = new int[no_of_threads];


        static int totalEvenCount = 0;
        static int totalOddCount = 0;
        static int totalMultipleOf3 = 0;
        static object lockObject = new object();
        // Below is the method for Inputting values in the Array
        static void InsertRandomNumbers()
        {
            Console.WriteLine("Inserting Random Numbers");
            Console.WriteLine($"Array Size: {size:N0}");
            Console.WriteLine("Generating random numbers...\n");

            Random rand = new Random();

            for (int i = 0; i < size; i++)
            {
                data[i] = rand.Next(1, 1000);

                // Show progress every 10 million elements
                if ((i + 1) % 10000000 == 0)
                {
                    Console.WriteLine($"Progress: {i + 1:N0} / {size:N0} elements inserted");
                }
            }

            Console.WriteLine("\n✓ Random number insertion completed!\n");
        }
        static void CountEvenFromFirstHalf()
        {
            Console.WriteLine("Counting Even Numbers from 1st Half");
            int halfSize = size / 2;
            int count = 0;

            for (int i = 0; i < halfSize; i++)
            {
                if (data[i] % 2 == 0)
                {
                    count++;
                }
            }

            lock (lockObject)
            {
                totalEvenCount = count;
            }

            Console.WriteLine($"✓ Even numbers in first half: {totalEvenCount:N0}\n");
        }
        static void CountOddFromSecondHalf()
        {
            Console.WriteLine("===== COUNTING ODD NUMBERS (SECOND HALF) =====");
            int halfSize = size / 2;
            int count = 0;

            for (int i = halfSize; i < size; i++)
            {
                if (data[i] % 2 != 0)
                {
                    count++;
                }
            }

            lock (lockObject)
            {
                totalOddCount = count;
            }

            Console.WriteLine($"✓ Odd numbers in second half: {totalOddCount:N0}\n");
        }
        static void CountMultipleOf3(Object obj)
        {
            int id = (int)obj;
            int part = size / no_of_threads;
            int start = id * part;
            int end = (id == no_of_threads - 1) ? size : start + part;
            int count = 0;

            Console.WriteLine($"[Thread-{id}] Processing part {id + 1}/4 (Indices {start:N0} to {end:N0})");

            for (int i = start; i < end; i++)
            {
                if (data[i] % 3 == 0)
                {
                    count++;
                }
            }

            lock (lockObject)
            {
                result[id] = count;
                totalMultipleOf3 += count;
            }

            Console.WriteLine($"[Thread-{id}] ✓ Multiples of 3 in part {id + 1}: {count:N0}");
        }

        static void Main(string[] args)
        {

            Console.WriteLine(" // ===== STEP 1: Input Thread (Must complete before other threads)");
            Thread inputThread = new Thread(InsertRandomNumbers);                        
            inputThread.Start();
            inputThread.Join();  // Wait for input thread to complete


            Console.WriteLine("STEP 2: Even and Odd Threads (Parallel Execution)"); 
            Thread evenThread = new Thread(CountEvenFromFirstHalf);
            Thread oddThread = new Thread(CountOddFromSecondHalf);
            

            evenThread.Start();
            oddThread.Start();

            evenThread.Join();
            oddThread.Join();

            Console.WriteLine("STEP 3: Multiple of 3 Threads (4 Parts in Parallel) ");
            Thread[] multipleOf3Threads = new Thread[no_of_threads];

            for (int i = 0; i < no_of_threads; i++)
            {
                multipleOf3Threads[i] = new Thread(CountMultipleOf3);
                multipleOf3Threads[i].Start(i);
            }

            // Wait for all multiple of 3 threads to complete
            for (int i = 0; i < no_of_threads; i++)
            {
                multipleOf3Threads[i].Join();
            }



        }
    }
}
