using System;

namespace QuickSort
{
    public class Student
    {
        private string name;
        private double grade;

        public Student(string name, double grade)
        {
            this.name = name;
            this.grade = grade;
        }
        public override string ToString()
        {
            return $"{name} : {grade}";
        }
        public static bool CompareName(object a, object b)
        {
            if (a is Student s1 && b is Student s2)
            {
                return s1.name.CompareTo(s2.name) > 0; 
            }
            return false;
        }

        public static bool CompareGrade(object a, object b)
        {
            if (a is Student s1 && b is Student s2)
            {
                return s1.grade <
                    s2.grade; 
            }
            return false;
        }
    }
}
