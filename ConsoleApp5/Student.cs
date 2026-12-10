using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp5
{
internal class Student
    {

        private string Name;

        private double Grade;
        public string GetName()
        {
            return Name;
        }
        public void SetName(string name)
        {
            Name = name;
        }

        public double GetGrade()
        {
            return Grade;
        }
        public void SetGrade(double grade)
        {
            Grade = grade;
        }

    }
}
