using System;
class Jagged
{
    static void Main(string[] args)
    {
        string[] studentNames = new string[5];
        string[][] studentSubjects = new string[5][];
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"enter name of student {i + 1}: ");
            studentNames[i] = Console.ReadLine();

            Console.WriteLine($"enter how many subjects has {studentNames[i]} taken?");
            int subjectCount = int.Parse(Console.ReadLine());

            studentSubjects[i] = new string[subjectCount];

            for (int j = 0; j < subjectCount; j++)
            {
                Console.WriteLine($"enter subject {j + 1} for {studentNames[i]}: ");
                studentSubjects[i][j] = Console.ReadLine();
            }
            Console.WriteLine();
        }
        for (int i = 0; i < 5; i++)
        {
            Console.WriteLine($"Student Name: {studentNames[i]}");
            Console.WriteLine("Subjects: ");
            for (int j = 0; j < studentSubjects[i].Length; j++)
            {
                Console.WriteLine($"- {studentSubjects[i][j]}");
            }
            Console.WriteLine(); // Empty line after each student
        }
    }
}