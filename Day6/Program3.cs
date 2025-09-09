// using System;

// class Program
// {
//     static void Main()
//     {
//         // First try-catch for divide by zero
//         try
//         {
//             int a = 10;
//             int b = 0;
//             int result = a / b;
//             Console.WriteLine("Result: " + result);
//         }
//         catch (DivideByZeroException ex)
//         {
//             Console.WriteLine("Error: Cannot divide by zero!");
//         }

//         // Second try-catch for array index error
//         try
//         {
//             int[] arr = { 43, 44, 45 };
//             Console.WriteLine("The value is: " + arr[5]); // Invalid index
//         }
//         catch (IndexOutOfRangeException e)
//         {
//             Console.WriteLine("Error: Index out of bounds!");
//         }

//         Console.WriteLine("End of program.");
//     }
// }
