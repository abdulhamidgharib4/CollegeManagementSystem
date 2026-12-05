using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeManagementSystem
{
    public class TeachingAssistant : Employee 
    {
        public TeachingAssistant(int id, string name, int age, double baseSalary) : base(id, name, age, baseSalary)
        {
        }

        public override string GetRole()
        {
            throw new NotImplementedException();
        }

        public override double CalculateSalary(int nocourses)
        {
            return BaseSalary + (nocourses * 500);
        }



    }
}
