using System;
using System.Collections.Generic;
using System.Numerics;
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
            if (course == null)
                throw new ArgumentNullException(nameof(course), "Course cannot be null.");
            if (grade < 0 || grade > 100)
                throw new ArgumentOutOfRangeException(nameof(grade), "Grade must be between 0 and 100.");
            if (!RegisteredCourses.Contains(course))
                throw new InvalidOperationException("Cannot add grade for a course that is not registered.");
            if (Grades.ContainsKey(course))
                throw new InvalidOperationException("Grade for this course has already been added.");
            Grades.Add(course, grade);
        }

        public double CalculateGPA()
        {
            int totalCredits = 0;

            double totalGradePoints = 0;
            foreach (var kvp in Grades)
            {
                totalGradePoints += kvp.Value * kvp.Key.CreditHours;
                totalCredits += kvp.Key.CreditHours;
            }


            if (totalCredits == 0)
                return 0;
            return (totalGradePoints / totalCredits)*.04;
        }

        public override string GetRole()
        {
            return "Student";
        }
        public void RegisterCourse(Course course)
        {
            if (course == null)
                throw new ArgumentNullException(nameof(course), "Course cannot be null.");
            if (!RegisteredCourses.Contains(course))
            {
                RegisteredCourses.Add(course);
            }
            else
            {
                throw new InvalidOperationException("Course is already registered.");
            }
        }
        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Level: {Level}");
            Console.WriteLine("Registered Courses:");
            foreach (var course in RegisteredCourses)
            {
                Console.WriteLine($"- {course.Code} - {course.Name} - {course.CreditHours} Hours");   
            }
        }

      
    }
}
