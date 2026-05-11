using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace _2_9_2026_Sir_Ali__PDC
{
    internal class Program
    {
        static Random globalRandom = new Random();

        public static void buy_personally(string movie, int num)
        {
            Console.WriteLine($"{movie} ticket {num} purchased in person");
            Thread.Sleep(2000);
        }

        public static void card_Payment(string movie, int num)
        {
            Console.WriteLine($"{movie} ticket {num} purchased by card");
            Thread.Sleep(2000);
        }

        public static void cash_Payment(string movie, int num)
        {
            Console.WriteLine($"{movie} ticket {num} purchased by cash");
            Thread.Sleep(2000);
        }

        public static void buyOnline(string movie, int num)
        {
            Console.WriteLine($"{movie} ticket {num} purchased online");
            Thread.Sleep(2000);
        }

        static void Main(string[] args)
        {
            List<string> movies = new List<string>()
            {
                "Cars", "UP", "Shrek", "Tangled", "Ice Age"
            };

            Task t1 = Task.Factory.StartNew(() =>
            {
                Random num = new Random(Guid.NewGuid().GetHashCode());
                for (int i = 0; i < 1000; i++)
                {
                    string randomMovie = movies[num.Next(movies.Count)];
                    int number = num.Next(1, 1000);
                    buyOnline(randomMovie, number);
                }
            });

            Task t2 = Task.Factory.StartNew(() =>
            {
                Random num = new Random(Guid.NewGuid().GetHashCode());
                for (int i = 0; i < 1000; i++)
                {
                    string randomMovie = movies[num.Next(movies.Count)];
                    int number = num.Next(1, 1000);
                    buy_personally(randomMovie, number);
                }
            });

            Task t3 = Task.Factory.StartNew(() =>
            {
                Random num = new Random(Guid.NewGuid().GetHashCode());
                for (int i = 0; i < 1000; i++)
                {
                    string randomMovie = movies[num.Next(movies.Count)];
                    int number = num.Next(1, 1000);
                    cash_Payment(randomMovie, number);
                }
            });

            Task t4 = Task.Factory.StartNew(() =>
            {
                Random num = new Random(Guid.NewGuid().GetHashCode());
                for (int i = 0; i < 1000; i++)
                {
                    string randomMovie = movies[num.Next(movies.Count)];
                    int number = num.Next(1, 1000);
                    card_Payment(randomMovie, number);
                }
            });

            Task.WaitAll(t1, t2, t3, t4);
            Console.WriteLine("All Tickets Processed");
        }
    }
}
