using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _3_16__Sir_Afrasiab_Assignment_
{
    class Program
    {
        static ManualResetEvent otpEvent = new ManualResetEvent(false);
        static string generatedOTP;
        static string userOTP;
        static bool isVerified = false;

        static void Main()
        {
            Task otpTask = Task.Run(() => GenerateOTP());
            Task paymentTask = Task.Run(() => ProcessPayment());

            otpTask.Wait();

            while (!isVerified)
            {
                Console.Write("Enter the OTP: ");
                userOTP = Console.ReadLine();

                otpEvent.Set();
                Thread.Sleep(100);

                if (!isVerified)
                {
                    otpEvent.Reset();
                    Console.WriteLine("Try Again...\n");
                }
            }

            paymentTask.Wait();
            Console.WriteLine("Program Finished.");
        }

        static void GenerateOTP()
        {
            Random rand = new Random();
            generatedOTP = rand.Next(100000, 999999).ToString();

            Console.WriteLine("Sending OTP to user...");
            Console.WriteLine("Generated OTP (simulation): " + generatedOTP);
        }

        static void ProcessPayment()
        {
            while (!isVerified)
            {
                Console.WriteLine("Waiting for OTP...");
                otpEvent.WaitOne();

                if (userOTP == generatedOTP)
                {
                    Console.WriteLine("OTP Matched. Login Successful!");
                    isVerified = true;
                }
                else
                {
                    Console.WriteLine("OTP Incorrect. Login Failed!");
                }
            }
        }
    }
}
