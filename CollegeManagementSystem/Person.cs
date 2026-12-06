using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeManagementSystem
{
    public abstract class Person
    {
        private int id;
        private string name;
        private int age;

        public int ID 
        {
            get { return id; }
            set
            {
                if (value <= 0)
                {
                  throw new ArgumentException("ID must be a positive integer.");
                }
                else
                {
                    id = value;
                }

            }
        }

        public string Name { 
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Name cannot be null or empty.");
                }
                else
                {
                    name = value;
                }
            }
        }

        public int Age {
            get { return age; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Age must be a positive integer.");
                }
                else
                {
                    age = value;
                }
            }
        }

        protected Person(int id, string name, int age)
        {
            ID = id;
            Name = name;
            Age = age;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"ID: {ID}, Name: {Name}, Age: {Age}");
        }

        public abstract string GetRole();
        
        

    }
}
