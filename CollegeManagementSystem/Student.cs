using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeManagementSystem
{
    public class Student : Person, IGradable
    {
        public Student(int id, string name, int age) : base(id, name, age)
        {
        }

        public double AddGrade()
        {
            throw new NotImplementedException();
        }

        public double CalculateGPA()
        {
            throw new NotImplementedException();
        }

        public override string GetRole()
        {
            throw new NotImplementedException();
        }
    }
}
