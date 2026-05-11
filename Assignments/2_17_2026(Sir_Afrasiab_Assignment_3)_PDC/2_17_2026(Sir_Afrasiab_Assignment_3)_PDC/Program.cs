using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.IO;

namespace _2_17_2026_Sir_Afrasiab_Assignment_3__PDC
{
    public class Student
    {
        public string student_id;
        public string name;
        public DateTime date_of_birth;
        public string gender;
        public string discipline;
        public int semester;
        public string section;
        public double cgpa;
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = File.ReadAllLines("students_1000.txt")
                .Skip(1)
                .Select(line =>
                {
                    var data = line.Split(',');
                    return new Student
                    {
                        student_id = data[0],
                        name = data[1],
                        date_of_birth = DateTime.Parse(data[2]),
                        gender = data[3],
                        discipline = data[4],
                        semester = int.Parse(data[5]),
                        section = data[6],
                        cgpa = double.Parse(data[7])

                    };
                }).ToList();

            Task parentTask = Task.Factory.StartNew(() =>
            {
                Task.Factory.StartNew(() =>
                {
                    var departments = students.GroupBy(s => s.discipline);
                    foreach (var dept in departments)
                    {
                        File.WriteAllLines(dept.Key + ".txt",
                            dept.Select(s => $"{s.student_id} , {s.name},{s.gender},{s.semester},{s.section},{s.cgpa}"));
                    }

                }, TaskCreationOptions.AttachedToParent);
                Task.Factory.StartNew(() =>
                {
                    var filtered = students
                    .Where(s => s.cgpa < 3.5)
                    .OrderBy(s => s.discipline)
                    .ThenBy(s => s.gender)
                    .ThenBy(s => s.name);

                    File.WriteAllLines("LowCGPA.txt",
                        filtered.Select(s => $"{s.student_id},{s.name}, {s.discipline}, {s.gender},{s.cgpa}"));


                } ,TaskCreationOptions.AttachedToParent);
                Task.Factory.StartNew(() =>
                {
                    var totalDepartments = students.Select(s => s.discipline).Distinct().Count();
                    Console.WriteLine("Total Departments: " + totalDepartments);

                    var deptGroups = students.GroupBy(s => s.discipline);

                    foreach (var dept in deptGroups)
                    {
                        Console.WriteLine("Department: " + dept.Key);
                        Console.WriteLine("Total Students: " + dept.Count());
                        Console.WriteLine("Male: " + dept.Count(s => s.gender == "Male"));
                        Console.WriteLine("Female: " + dept.Count(s => s.gender == "Female"));

                        var semGroup = dept.GroupBy(s => s.semester);
                        foreach (var sem in semGroup)
                        {
                            var secGroup = sem.GroupBy(s => s.section);
                            foreach (var sec in secGroup)
                            {
                                Console.WriteLine("Semester " + sem.Key + " Section " + sec.Key + " Count: " + sec.Count());
                            }
                        }
                    }

                    var avgDept = students.GroupBy(s => s.discipline)
                        .Select(g => new { dept = g.Key, avg = g.Average(s => s.cgpa) });

                    var highest = avgDept.OrderByDescending(x => x.avg).First();
                    var lowest = avgDept.OrderBy(x => x.avg).First();

                    Console.WriteLine("Highest Avg CGPA Dept: " + highest.dept);
                    Console.WriteLine("Lowest Avg CGPA Dept: " + lowest.dept);

                }, TaskCreationOptions.AttachedToParent);


            });
            parentTask.Wait();
            Console.WriteLine("All Tasks Completed");
        }



        
    }
}
