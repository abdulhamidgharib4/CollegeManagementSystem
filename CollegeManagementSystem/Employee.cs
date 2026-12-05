using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeManagementSystem
{
    public abstract class Employee : Person, IPayable
    {

        private double _baseSalary;

        public double BaseSalary
        {
            get { return _baseSalary; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Base salary must be a positive integer.");
                }
                else
                {
                    _baseSalary = value;
                }
            }
        }


        protected Employee(int id, string name, int age, double baseSalary) : base(id, name, age)
        {
            BaseSalary = baseSalary;
        }



        public virtual double CalculateSalary(int nocourses)
        {
            return BaseSalary + (nocourses * 1000);
        }
    }
}
