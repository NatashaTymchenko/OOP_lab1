using System;

namespace Entities
{
    public class StudentProcessor
    {
        
        public Student[] FindSpringBornFourthYears(Student[] students)
        {
            if (students == null) return new Student[0];

            int count = 0;
            foreach (var student in students)
            {
                string[] dateParts = student.BirthDate.Split('-');
                if (dateParts.Length == 3 && int.TryParse(dateParts[1], out int month))
                {
                    bool isSpring = month >= 3 && month <= 5;
                    if (student.Course == 4 && isSpring)
                        count++;
                }
            }

            Student[] result = new Student[count];
            int index = 0;

            foreach (var student in students)
            {
                string[] dateParts = student.BirthDate.Split('-');
                if (dateParts.Length == 3 && int.TryParse(dateParts[1], out int month))
                {
                    bool isSpring = month >= 3 && month <= 5;
                    if (student.Course == 4 && isSpring)
                    {
                        result[index] = student;
                        index++;
                    }
                }
            }

            return result;
        }
    }
}
