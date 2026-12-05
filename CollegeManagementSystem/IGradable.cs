using System;
using System.Collections.Generic;
using System.Text;

namespace CollegeManagementSystem
{
    interface IGradable
    {
        void AddGrade(Course course, double grade);
        double CalculateGPA();
    }
}
