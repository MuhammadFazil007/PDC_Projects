using System;
using System.Threading;
using System.Threading.Tasks;

namespace NADRA_Simulation
{
    class Program
    {
        static void Main()
        {
            Task[] persons = new Task[3];

            for (int i = 1; i <= 3; i++)
            {
                int applicantNo = i;
                persons[i - 1] = Task.Run(() => HandleRegistration(applicantNo));
            }

            Task.WaitAll(persons);
            Console.WriteLine("\nAll registrations completed.");
        }

        static void HandleRegistration(int applicantNo)
        {
            
            ManualResetEvent step1Done = new ManualResetEvent(false);
            ManualResetEvent step2Done = new ManualResetEvent(false);
            ManualResetEvent step3Done = new ManualResetEvent(false);
            ManualResetEvent step4Done = new ManualResetEvent(false);

            Console.WriteLine($"\nApplicant {applicantNo} entered the system.");

            
            Console.WriteLine($"Applicant {applicantNo}: Token generated");
            Thread.Sleep(400);
            step1Done.Set();

            
            step1Done.WaitOne();
            Console.WriteLine($"Applicant {applicantNo}: Photo captured");
            Thread.Sleep(400);
            step2Done.Set();

            
            step2Done.WaitOne();
            Console.WriteLine($"Applicant {applicantNo}: Biometrics recorded");
            Thread.Sleep(400);
            step3Done.Set();

            
            step3Done.WaitOne();
            Console.WriteLine($"Applicant {applicantNo}: Data verification started");
            Thread.Sleep(400);

            Random random = new Random(Guid.NewGuid().GetHashCode());
            bool hasRelative = random.Next(2) == 0;

            if (hasRelative)
            {
                Console.WriteLine($"Applicant {applicantNo}: Verified via relative");
            }
            else
            {
                Console.WriteLine($"Applicant {applicantNo}: Attestation process initiated");
                Thread.Sleep(400);
                Console.WriteLine($"Applicant {applicantNo}: Attestation done");
            }

            step4Done.Set();

            
            step4Done.WaitOne();
            Console.WriteLine($"Applicant {applicantNo}: Application submitted successfully");
        }
    }
}