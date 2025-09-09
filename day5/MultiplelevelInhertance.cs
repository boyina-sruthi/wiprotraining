using System;

interface IEmployee
{
    void Work();
}

interface IStudent
{
    void Study();
}

public class Person : IEmployee, IStudent
{
    public void Work()
    {
        Console.WriteLine("Person is working.");
    }

    public void Study()
    {
        Console.WriteLine("Person is studying.");
    }
}

class Program
{
    static void Main()
    {
        Person person = new Person();
        person.Work();
        person.Study();
    }
}
