using DataAccess;
using Entities;
using System;

namespace ConsoleApp
{
    internal class Program
    {
        private const string FilePath = "students.txt";

        private static readonly FileRepository _repository = new FileRepository();
        private static readonly ConsoleMenu _menu = new ConsoleMenu();
        private static readonly StudentProcessor _processor = new StudentProcessor();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Student[] students = _repository.ReadStudents(FilePath);

            bool running = true;
            while (running)
            {
                int choice = _menu.ShowMainMenu();

                switch (choice)
                {
                    case 1:
                        _menu.DisplayStudents(students);
                        break;
                    case 2:
                        Student newStudent = _menu.ReadNewStudentData();
                        students = AddStudent(students, newStudent);
                        _repository.WriteStudents(FilePath, students);
                        _menu.DisplayMessage("Student successfully added and saved to file.");
                        break;
                    case 3:
                        Student[] found = _processor.FindSpringBornFourthYears(students);
                        _menu.DisplayMessage("\n--- SEARCH RESULT ---");
                        _menu.DisplayStudents(found);
                        break;
                    case 4:
                        DemonstrateAbilities();
                        break;
                    case 0:
                        running = false;
                        break;
                    default:
                        _menu.DisplayMessage("Unknown command.");
                        break;
                }
            }
        }

        private static Student[] AddStudent(Student[] array, Student newStudent)
        {
            Student[] newArray = new Student[array.Length + 1];
            for (int i = 0; i < array.Length; i++)
                newArray[i] = array[i];
            newArray[array.Length] = newStudent;
            return newArray;
        }

        private static void DemonstrateAbilities()
        {
            _menu.DisplayMessage("\n--- DEMONSTRATING ABILITIES ---");
            IParachutable[] jumpers = new IParachutable[]
            {
                new Student("Alice", "Smith", 4, "AB123456", "20-03-2003"),
                new Baker("John", "Brown", 8),
                new Entrepreneur("Emma", "Johnson", "SkyCorp")
            };

            foreach (var j in jumpers)
            {
                _menu.DisplayMessage(j.JumpWithParachute());
            }
        }
    }
}
