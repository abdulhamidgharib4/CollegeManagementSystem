using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeManagementSystem
{
    internal class TeachingAssistant : Employee
    {
        public TeachingAssistant(int id, string name, int age) : base(id, name, age)
        {
        }

        public override string GetRole()
        {
            throw new NotImplementedException();
        }
    }
}
