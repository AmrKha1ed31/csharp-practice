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
    static string compare(Student student1, Student student2,Student student3)
    {
        if (student1.GetGrade() > student2.GetGrade() && student1.GetGrade() > student3.GetGrade()      )
        {   
           return student1.GetName();
        }
        else if (student2.GetGrade() > student1.GetGrade() && student2.GetGrade() > student3.GetGrade())
        {
            return student2.GetName();
        }
        else { 
            return student3.GetName();
        }
    }
}
