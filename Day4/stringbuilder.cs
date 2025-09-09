// using System;
// using System.Text;  // ✅ Required for StringBuilder

// namespace StringBuilderExample
// {
//     class Builder
//     {
//         static void Main()
//         {
//             string name = "niti";
//             name += "Dwivedi";
//             // Strings are immutable: name += "..." creates a new string object

//             StringBuilder sb = new StringBuilder();
//             for (int i = 0; i < 10; i++)
//             {
//                 sb.Append(i);  // ✅ Correct method with capital 'A'
//             }

//             string result = sb.ToString();
//             Console.WriteLine("Result from StringBuilder: " + result);
//         }
//     }
// }
