// using System;
// namespace oops.multilvel
// {
//     public class Person
//     {
//         public string Name { get; set; }
//         public Person(string name)
//         {
//             Name = name;
//         }
//         public void Driving()
//         {
//             Console.WriteLine("The person can drive car and his name is  : " + Name);
//         }
//     }
//     public class Student : Person
//     {
//         public int RollNumber;
//         public Student(string name, int rollNumber) : base(name)
//         {
//             RollNumber = rollNumber;
//         }
//         public void Study()
//         {
//             Console.WriteLine(Name + " is studying. Roll No : " + RollNumber);
//         }
//     }
//     public class Teacher : Student
//     {
//         public string Subject;
//         public Teacher(string name, int rollNumber, string subject) : base(name, rollNumber)
//         {
//             Subject = subject;
//         }
//         public void Teach()
//         {
//             Console.WriteLine(Name + "is teaching " + Subject);
//         }
//     }
//     class Program
//     {
//         static void Main()
//         {
//             Teacher t = new Teacher("Sruthi", 1206, "Science");
//             t.Driving();
//             t.Study();
//             t.Teach();
//         }
//     }
// }