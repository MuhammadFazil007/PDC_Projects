using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _3_9_SirAfrasiab_Task 
{
    internal class Program
    {
        static int temperature = 10;
        static AutoResetEvent increaseSignal = new AutoResetEvent(false);
        static AutoResetEvent decreaseSignal = new AutoResetEvent(false);
        static void temp_rise_fall()
        {
            while(true)
            {
                temperature += 1;

                if(temperature <= 15)
                {
                    increaseSignal.Set();
                    
                }
                else if (temperature >= 27)
                {
                    decreaseSignal.Set();
                }

            }

        }
        static void increasetemperature()
        {
            while (true)
            {
                increaseSignal.WaitOne();
                while(temperature < 15)
                {
                    temperature++;
                    Console.WriteLine($"Increasing the Temperature "+ temperature);
                    
                }
            }

        }
        static void decreaseTemperature()
        {
            while(true)
            {
                decreaseSignal.WaitOne();
                while(temperature > 27)
                {
                    temperature--;
                    Console.WriteLine($"Decreasing the Temperature "+ temperature);
                    
                }
            }

        }
        static void Main(string[] args)
        {
            Task t1 = Task.Run(() =>
            {
                temp_rise_fall();
                Thread.Sleep(1000);

            });
            Task t2 = Task.Run(() =>
            {
                increasetemperature();
                Thread.Sleep(1000);

            });
            Task t3 = Task.Run(() =>
            {
                decreaseTemperature();
                Thread.Sleep(1000);

            });
           
        }
    }
}
