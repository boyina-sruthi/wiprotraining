// using System;

// public delegate int CalculateInvoice(int tuitionFees, int transportFees);  // Delegate to calculate invoice
// public delegate void PrintInvoice(int totalAmount);                        // Delegate to print invoice

// class InvoiceSystem
// {
//     // Admin's method to calculate total invoice
//     public static int AdminCalculate(int tuition, int transport)
//     {
//         return tuition + transport;
//     }

//     // Method to print the invoice
//     public static void DisplayInvoice(int total)
//     {
//         Console.WriteLine("\n========== INVOICE ==========");
//         Console.WriteLine($"Total Invoice Amount: {total}");
//         Console.WriteLine("=============================");
//     }

//     static void Main()
//     {
//         // Get input from user
//         Console.Write("Enter Tuition Fees: ");
//         int tuitionFees = Convert.ToInt32(Console.ReadLine());

//         Console.Write("Enter Transport Fees: ");
//         int transportFees = Convert.ToInt32(Console.ReadLine());

//         // Assign delegates
//         CalculateInvoice calc = new CalculateInvoice(AdminCalculate);
//         PrintInvoice print = new PrintInvoice(DisplayInvoice);

//         // Call delegate to calculate
//         int totalAmount = calc(tuitionFees, transportFees);

//         // Call delegate to print
//         print(totalAmount);
//     }
// }
