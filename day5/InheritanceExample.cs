// using System;

// namespace InheritanceExample
// {
//     // Base class
//     public class Person
//     {
//         public string Name;

//         // Constructor of base class
//         public Person(string name)
//         {
//             Name = name;
//             Console.WriteLine("Person constructor called");
//         }

//         public void Greet()
//         {
//             Console.WriteLine("Hello, I am " + Name);
//         }
//     }

//     // Derived class
//     public class Student : Person
//     {
//         public int RollNumber;

//         // Constructor of derived class
//         public Student(string name, int rollNumber) : base(name)  // calls Person constructor
//         {
//             RollNumber = rollNumber;
//             Console.WriteLine("Student constructor called");
//         }

//         public void Study()
//         {
//             Console.WriteLine(Name + " with Roll No " + RollNumber + " is studying.");
//         }
//     }

//     // Main program
//     class Program
//     {
//         static void Main()
//         {
//             // Creating an instance of Student
//             Student stud = new Student("Sruthi", 1206);

//             stud.Greet();   // Inherited method
//             stud.Study();   // Own method
//         }
//     }
// }


