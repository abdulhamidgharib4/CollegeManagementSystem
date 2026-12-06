using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeManagementSystem
{
    public class TeachingAssistant : Employee 
    {
        private double salary;
        private List<Course> courses = new List<Course>();
        public TeachingAssistant(int id, string name, int age, double baseSalary) : base(id, name, age, baseSalary)
        {
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Base Salary: {BaseSalary}");
            Console.WriteLine($"Number of Courses: {courses.Count}");
            Console.WriteLine($"Calculated Salary: {CalculateSalary()}");

        }
        public override string GetRole()
        {
            return "Teaching Assistant";
        }
        
        public override double CalculateSalary()
        {
            int nocourses = courses.Count;
            salary = BaseSalary + (nocourses * 500);
            return salary;
        }

        public void AssignCourse(Course course)
        {
            if (course == null)
                throw new ArgumentNullException(nameof(course), "Course cannot be null.");
            if (!courses.Contains(course))
            {
                courses.Add(course);
            }
        }

    }
}
