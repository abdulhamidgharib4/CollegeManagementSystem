using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeManagementSystem
{
    public class Instructor : Employee
    {
        public Instructor(int id, string name, int age) : base(id, name, age)
        {
        }

        public override string GetRole()
        {
            throw new NotImplementedException();
        }

    }
}
