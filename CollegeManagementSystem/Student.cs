using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeManagementSystem
{
    public class Student : Person, IGradable
    {
        private int level;
        private Dictionary<Course, double> grades = new Dictionary<Course, double>();

        private List<Course> registeredcourses = new List<Course>();
        public int Level
        {
            get { return level; }
            set
            {
                if (value < 1 || value > 4)
                    throw new ArgumentOutOfRangeException(nameof(value), "Level must be between 1 and 4.");

                level = value;
            }
        }

        public List<Course> RegisteredCourses
        {
            get { return registeredcourses; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value), "Courses list cannot be null.");

                registeredcourses = value;
            }
        }

        public Dictionary<Course, double> Grades 
        {
            get { return grades; }
            set
            {
                if (value == null)
                    throw new ArgumentNullException(nameof(value), "Grades dictionary cannot be null.");
                grades = value;
            }
        }

        public Student(int id, string name, int age, int level): base(id, name, age)
        {
            Level = level;
        }

        public void AddGrade(Course course, double grade)
        {
            throw new NotImplementedException();
        }

        public double CalculateGPA()
        {
            throw new NotImplementedException();
        }

        public override string GetRole()
        {
            return "Student";
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Level: {Level}");
            Console.WriteLine("Registered Courses:");
            foreach (var course in RegisteredCourses)
            {
                Console.WriteLine($"- {course}");
            }
        }
    }
}
