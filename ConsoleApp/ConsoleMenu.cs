using Entities;
using System;

namespace ConsoleApp
{
    public class ConsoleMenu
    {
        public int ShowMainMenu()
        {
            Console.WriteLine("\n--- MAIN MENU ---");
            Console.WriteLine("1. Show all students");
            Console.WriteLine("2. Add a new student");
            Console.WriteLine("3. Find 4th year students born in spring");
            Console.WriteLine("4. Demonstrate abilities (Jump with parachute)");
            Console.WriteLine("0. Exit");
            Console.Write("Your choice: ");
            int.TryParse(Console.ReadLine(), out int choice);
            return choice;
        }

        public void DisplayStudents(Student[] students)
        {
            if (students == null || students.Length == 0)
            {
                Console.WriteLine("No students found.");
                return;
            }

            Console.WriteLine("\n--- STUDENT LIST ---");
            foreach (var s in students)
            {
                Console.WriteLine($"Name: {s.GetFullName()}, Course: {s.Course}, ID: {s.StudentID}, BirthDate: {s.BirthDate}");
            }
        }

        public Student ReadNewStudentData()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("\n--- ADD NEW STUDENT ---");
                    Console.Write("First name: ");
                    string firstName = Console.ReadLine();
                    Console.Write("Last name: ");
                    string lastName = Console.ReadLine();
                    Console.Write("Course (1-6): ");
                    int course = int.Parse(Console.ReadLine());
                    Console.Write("Student ID (format: AA123456): ");
                    string studentId = Console.ReadLine();
                    Console.Write("Birth date (DD-MM-YYYY): ");
                    string birthDate = Console.ReadLine();

                    return new Student(firstName, lastName, course, studentId, birthDate);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Input error: {ex.Message}. Try again.");
                }
            }
        }

        public void DisplayMessage(string message)
        {
            Console.WriteLine(message);
        }
    }
}
