using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace _2_2_2026_Sir_Afrasiab_Assignment_2__PDC
{
    internal class Program
    {
        static CountdownEvent cde = new CountdownEvent(4);
        static List<Student> sectionA = new List<Student>
        {
            new Student { Name="Ali", Gender="Male", RollNo="A01" },
            new Student { Name="Sara", Gender="Female", RollNo="A02" },
            new Student { Name="Ahmed", Gender="Male", RollNo="A03" },
            new Student { Name="Ayesha", Gender="Female", RollNo="A04" },
            new Student { Name="Laraib", Gender="Female", RollNo="A05" }
        };

        static List<Student> sectionB = new List<Student>
        {
            new Student { Name="Bilal", Gender="Male", RollNo="B01" },
            new Student { Name="Hina", Gender="Female", RollNo="B02" },
            new Student { Name="Usman", Gender="Male", RollNo="B03" },
            new Student { Name="Zara", Gender="Female", RollNo="B04" },
            new Student { Name="Taha", Gender="Male", RollNo="B05" }
        };

        static List<Student> sectionC = new List<Student>
        {
            new Student { Name="Saad", Gender="Male", RollNo="C01" },
            new Student { Name="Iqra", Gender="Female", RollNo="C02" },
            new Student { Name="Danish", Gender="Male", RollNo="C03" },
            new Student { Name="Noor", Gender="Female", RollNo="C04" },
            new Student { Name="Farhan", Gender="Male", RollNo="C05" }
        };

        static List<Student> sectionD = new List<Student>
        {
            new Student { Name="Kashif", Gender="Male", RollNo="D01" },
            new Student { Name="Fatima", Gender="Female", RollNo="D02" },
            new Student { Name="Omar", Gender="Male", RollNo="D03" },
            new Student { Name="Maham", Gender="Female", RollNo="D04" },
            new Student { Name="Yasir", Gender="Male", RollNo="D05" }
        };

        static void ProcessSection(object obj)
        {
            var data = (Tuple<string, List<Student>>)obj;

            string sectionName = data.Item1;
            List<Student> students = data.Item2;

            int maleCount = 0;
            int femaleCount = 0;

            foreach (var s in students)
            {
                if (s.Gender == "Male")
                    maleCount++;
                else if (s.Gender == "Female")
                    femaleCount++;
            }
            

            Thread t = Thread.CurrentThread;\

            Console.WriteLine($"Section {sectionName} | Males: {maleCount} | Females: {femaleCount} " +
                $"| Thread ID: {t.ManagedThreadId} | Background: {t.IsBackground}"
            );

            
            cde.Signal();
        }


        static void Main(string[] args)
        { 
            ThreadPool.QueueUserWorkItem(
               ProcessSection, Tuple.Create("A", sectionA));

            ThreadPool.QueueUserWorkItem(
                ProcessSection, Tuple.Create("B", sectionB));

            ThreadPool.QueueUserWorkItem(
                ProcessSection, Tuple.Create("C", sectionC));

            ThreadPool.QueueUserWorkItem(
                ProcessSection, Tuple.Create("D", sectionD));

            
            cde.Wait();

            Console.WriteLine("\nAll sections processed successfully.");
            

        }
    }
}
