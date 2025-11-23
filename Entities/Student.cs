using System;
using System.Text.RegularExpressions;

namespace Entities
{
    public class Student : Person, IParachutable
    {
        public int Course { get; set; }
        public string StudentID { get; set; }
        public string BirthDate { get; set; }

        public Student(string firstName, string lastName, int course, string studentID, string birthDate)
            : base(firstName, lastName)
        {
            if (!Regex.IsMatch(studentID, @"^[A-Za-z]{2}\d{6}$"))
                throw new ArgumentException("Invalid student ID format. Use format: AA123456");

            if (!Regex.IsMatch(birthDate, @"^\d{2}-\d{2}-\d{4}$"))
                throw new ArgumentException("Invalid birth date format. Use format: DD-MM-YYYY");

            Course = course;
            StudentID = studentID;
            BirthDate = birthDate;
        }

        public string Study()
        {
            return $"Student {GetFullName()} is studying on course {Course}.";
        }

        public string JumpWithParachute()
        {
            return $"Student {GetFullName()} is jumping with a parachute!";
        }

        public override string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }
    }
}
