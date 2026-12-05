using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeManagementSystem
{
    public class Course
    {
        private string name;
        private string code;
        private int credithours;
        private Instructor instructor;

        public string Name
        {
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



        public string Code
        {
            get { return code; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Code cannot be null or empty.");
                }
                else
                {
                    code = value;
                }
            }
        }

        
        public int CreditHours
        {
            get { return credithours; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Credit hours must be a positive integer.");
                }
                else
                {
                    credithours = value;
                }
            }
        }

        public Instructor Instructor
        {
            get { return instructor; }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(value), "Instructor cannot be null.");
                }
                else
                {
                    instructor = value;
                }
            }
        }

        public Course(string name, string code, int credithours, Instructor instructor)
        {
            Name = name;
            Code = code;
            CreditHours = credithours;
            Instructor = instructor;
        }



    }
}
