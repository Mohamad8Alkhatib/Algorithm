using System;
using System.Collections.Generic;
using System.Text;

namespace Algorithm
{
    internal class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public double Exam1 { get; set; }
        public double Exam2 { get; set; }
        public double Average { get; private set; }
        public Grade Grade { get; set; }

        public Student() { }
        public Student(int id, string name, string city, double exam1, double exam2)
        {
            Id = id;
            Name = name;
            City = city;
            Exam1 = exam1;
            Exam2 = exam2;
            CalculateAverage();
        }
        // لحساب معدل الطالب
        public void CalculateAverage()
        {
            Average = (Exam1 + Exam2) / 2;
        }
    }
}
