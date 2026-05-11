using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

namespace _1_19_2026_Sir_AliHassan_Task__PDC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" Enter the Number of Doctors You Want to Add");
            int count = Convert.ToInt32(Console.ReadLine());
            List<Doctors> doctors = new List<Doctors>();
            for(int i =0; i < count; i++)
            {
                Doctors doctor = new Doctors();
                Console.WriteLine($" Enter Doctor {i + 1} ID ");
                doctor.id = Convert.ToInt32(Console.ReadLine());
            }


        }
    }
}
