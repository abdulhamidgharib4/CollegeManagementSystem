using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeManagementSystem
{
    public class Instructor : Employee
    {
        public Instructor(int id, string name, int age, double baseSalary) : base(id, name, age, baseSalary)
        {

        }

        public override string GetRole()
        {
            throw new NotImplementedException();
        }

        public override double CalculateSalary (int nocourses)
        {
            return BaseSalary + (nocourses * 2000);
        }
    }
}
