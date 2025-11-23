using Entities;
using System;
using System.IO;
using System.Text;

namespace DataAccess
{
    public class FileRepository
    {
        public void WriteStudents(string filePath, Student[] students)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                foreach (var student in students)
                {
                    writer.WriteLine("Student " + student.GetFullName().Replace(" ", ""));
                    writer.WriteLine("{");
                    writer.WriteLine($"  \"firstname\": \"{student.FirstName}\",");
                    writer.WriteLine($"  \"lastname\": \"{student.LastName}\",");
                    writer.WriteLine($"  \"course\": \"{student.Course}\",");
                    writer.WriteLine($"  \"studentId\": \"{student.StudentID}\",");
                    writer.WriteLine($"  \"birthDate\": \"{student.BirthDate}\"");
                    writer.WriteLine("};");
                }
            }
        }

        public Student[] ReadStudents(string filePath)
        {
            if (!File.Exists(filePath)) return new Student[0];

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            int count = 0;

            foreach (string line in lines)
            {
                if (line.Trim().StartsWith("Student"))
                    count++;
            }

            if (count == 0) return new Student[0];

            Student[] students = new Student[count];
            int currentIndex = -1;
            string firstName = "", lastName = "", studentId = "", birthDate = "";
            int course = 0;

            foreach (string line in lines)
            {
                if (line.Trim().StartsWith("Student"))
                    currentIndex++;
                else if (line.Contains("\"firstname\""))
                    firstName = ParseValue(line);
                else if (line.Contains("\"lastname\""))
                    lastName = ParseValue(line);
                else if (line.Contains("\"course\""))
                    course = int.Parse(ParseValue(line));
                else if (line.Contains("\"studentId\""))
                    studentId = ParseValue(line);
                else if (line.Contains("\"birthDate\""))
                    birthDate = ParseValue(line);
                else if (line.Trim() == "};")
                    students[currentIndex] = new Student(firstName, lastName, course, studentId, birthDate);
            }

            return students;
        }

        private string ParseValue(string line)
        {
            return line.Split(':')[1].Trim().Replace("\"", "").Replace(",", "");
        }
    }
}
