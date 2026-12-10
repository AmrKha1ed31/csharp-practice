using ConsoleApp5;
using System;

internal class Program
{
    private static void Main(string[] args)
    {

        Console.WriteLine("Enter the name of student 1:");
        string name1 = Console.ReadLine();

        Console.WriteLine("Enter the grade of student 1:");
        double grade1 = double.Parse(Console.ReadLine());

        Student student1 = new Student();
        student1.SetName(name1);
        student1.SetGrade(grade1);




        Console.WriteLine("Enter the name of student 2:");

        string name2 = Console.ReadLine();


        Console.WriteLine("Enter the grade of student 2:");

        double grade2 = double.Parse(Console.ReadLine());

        Student student2 = new Student();
        student2.SetName(name2);
        student2.SetGrade(grade2);


        Console.WriteLine("Enter the name of student 3:");
        string name3 = Console.ReadLine();

        Console.WriteLine("Enter the grade of student 3:");
        double grade3 = double.Parse(Console.ReadLine());

        Student student3 = new Student();
        student3.SetName(name3);
        student3.SetGrade(grade3);

        string topStudent = compare(student1, student2, student3);
        Console.WriteLine($"The student with the highest grade is: {topStudent}");

    }
    static string compare(Student s1, Student s2,Student s3)
    {
       
         string top = s1.Name;
         double max = s1.Grade;
         if (s2.Grade > max) { max = s2.Grade; top = s2.Name; }
         if (s3.Grade > max) { max = s3.Grade; top = s3.Name; }
        return top;

        }
    }
}
