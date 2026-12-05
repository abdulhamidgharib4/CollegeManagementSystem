using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeManagementSystem
{
    public abstract class Employee : Person, IPayable
    {
        protected Employee(int id, string name, int age) : base(id, name, age)
        {

        }

        public double CalculateSalary()
        {
            throw new NotImplementedException();
        }
    }
}
