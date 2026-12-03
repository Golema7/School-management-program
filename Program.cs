
using System;
using System.Collections.Generic;

namespace School_management
{
    internal class SchoolSystem
    {
        private static Dictionary<string, string> students =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private static Dictionary<string, string> teachers =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        private static Dictionary<string, Dictionary<string, List<int>>> grades =
            new Dictionary<string, Dictionary<string, List<int>>>(StringComparer.OrdinalIgnoreCase);

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine(@"
=================================
      SCHOOL MANAGEMENT SYSTEM
=================================

1. Add Student
2. View Students
3. Add Teacher
4. View Teachers
5. Enter Grade
6. Show Student Grades
7. Exit
");

                Console.Write("Choose an option: ");
                string input = Console.ReadLine() ?? "";

                switch (input)
                {
                    case "1":
                        AddStudent();
                        break;

                    case "2":
                        ViewStudents();
                        break;

                    case "3":
                        AddTeacher();
                        break;

                    case "4":
                        ViewTeachers();
                        break;

                    case "5":
                        EnterGrade();
                        break;

                    case "6":
                        ShowStudentGrades();
                        break;

                    case "7":
                        Console.WriteLine("Goodbye!");
                        return;

                    default:
                        Console.WriteLine("Invalid option!");
                        break;
                }

                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
            }
        }

        // STUDENTS

        static void AddStudent()
        {
            Console.Write("Enter student name: ");
            string name = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Student name cannot be empty!");
                return;
            }

            if (students.ContainsKey(name))
            {
                Console.WriteLine("This student is already registered!");
                return;
            }

            Console.Write("Enter student's class: ");
            string studentClass = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(studentClass))
            {
                Console.WriteLine("Class cannot be empty!");
                return;
            }

            students.Add(name, studentClass);

            Console.WriteLine($"{name} has been registered successfully!");
        }

        static void ViewStudents()
        {
            if (students.Count == 0)
            {
                Console.WriteLine("There are no registered students.");
                return;
            }

            Console.WriteLine("\nREGISTERED STUDENTS:");

            foreach (var student in students)
            {
                Console.WriteLine($"Name: {student.Key} | Class: {student.Value}");
            }
        }

        // TEACHERS

        static void AddTeacher()
        {
            Console.Write("Enter teacher name: ");
            string name = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Teacher name cannot be empty!");
                return;
            }

            if (teachers.ContainsKey(name))
            {
                Console.WriteLine("This teacher is already registered!");
                return;
            }

            Console.Write("Enter teacher's subject: ");
            string subject = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(subject))
            {
                Console.WriteLine("Subject cannot be empty!");
                return;
            }

            teachers.Add(name, subject);

            Console.WriteLine($"{name} has been registered successfully!");
        }

        static void ViewTeachers()
        {
            if (teachers.Count == 0)
            {
                Console.WriteLine("There are no registered teachers.");
                return;
            }

            Console.WriteLine("\nREGISTERED TEACHERS:");

            foreach (var teacher in teachers)
            {
                Console.WriteLine($"Name: {teacher.Key} | Subject: {teacher.Value}");
            }
        }

        // GRADES

        static void EnterGrade()
        {
            Console.Write("Enter student name: ");
            string studentName = Console.ReadLine() ?? "";

            if (!students.ContainsKey(studentName))
            {
                Console.WriteLine("Student is not registered!");
                return;
            }

            Console.Write("Enter subject: ");
            string subject = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(subject))
            {
                Console.WriteLine("Subject cannot be empty!");
                return;
            }

            Console.Write("Enter grade (2-6): ");
            string gradeInput = Console.ReadLine() ?? "";

            if (!int.TryParse(gradeInput, out int grade) || grade < 2 || grade > 6)
            {
                Console.WriteLine("Invalid grade! Grades must be between 2 and 6.");
                return;
            }

            if (!grades.ContainsKey(studentName))
            {
                grades.Add(studentName,
                    new Dictionary<string, List<int>>(StringComparer.OrdinalIgnoreCase));
            }

            if (!grades[studentName].ContainsKey(subject))
            {
                grades[studentName].Add(subject, new List<int>());
            }

            grades[studentName][subject].Add(grade);

            Console.WriteLine($"Grade {grade} has been added to {studentName}'s {subject} grades!");
        }

        static void ShowStudentGrades()
        {
            Console.Write("Enter student name: ");
            string studentName = Console.ReadLine() ?? "";

            if (!students.ContainsKey(studentName))
            {
                Console.WriteLine("Student is not registered!");
                return;
            }

            if (!grades.ContainsKey(studentName))
            {
                Console.WriteLine($"{studentName} has no grades yet.");
                return;
            }

            Console.WriteLine($"\nGRADES FOR {studentName.ToUpper()}:");

            foreach (var subject in grades[studentName])
            {
                Console.WriteLine($"\nSubject: {subject.Key}");

                foreach (int grade in subject.Value)
                {
                    Console.WriteLine($"Grade: {grade}");
                }
            }
        }
    }
}
