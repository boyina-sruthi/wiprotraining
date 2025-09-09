using System;
using System.Collections.Generic;


class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public Dictionary<string, int> SubjectMarks { get; set; }

    public Student(int id, string name)
    {
        Id = id;
        Name = name;
        SubjectMarks = new Dictionary<string, int>();
    }
    public double CalculateAverage()
    {
        if (SubjectMarks.Count == 0)
        {
            return 0;
        }
        int total = 0;
        foreach (var mark in SubjectMarks.Values)
        {
            total += mark;
        }

        return (double)total / SubjectMarks.Count;
    }
    public void DisplayDetails()
    {
        Console.WriteLine($"ID : {Id}, Name : {Name}");
        Console.WriteLine("Subjects and Marks : ");
        foreach (var subject in SubjectMarks)
        {
            Console.WriteLine($" {subject.Key}: {subject.Value}");

        }
        Console.WriteLine($"Average Score : {CalculateAverage():F2}\n");
    }
}
class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>();
        Student s1 = new Student(1, "Alice");
        s1.SubjectMarks.Add("Maths", 85);
        s1.SubjectMarks.Add("Science", 90);
        s1.SubjectMarks.Add("Social", 60);

        Student s2 = new Student(2, "sruthi");
        s2.SubjectMarks.Add("Maths", 90);
        s2.SubjectMarks.Add("Science", 95);
        s2.SubjectMarks.Add("Social", 50);

        students.Add(s1);
        students.Add(s2);

        foreach (var student in students)
        {
            student.DisplayDetails();
        }
    }
}