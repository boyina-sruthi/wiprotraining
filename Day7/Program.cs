// // See https://aka.ms/new-console-template for more information

// using System.Runtime.ExceptionServices;
// using static ABC;


// //Delegate - It is type safe that hold a reference to a method 
// // DelegateName my1 = new DelegateName(Print);

// //Admin delegate Is responsible generating a invoice;

// //Admin a = new Admin(Invoice);
// //A delegate also allows methods to be passed as a parameters and invoked dynamically(at runtime)
// //It is used to implement event handling


// //Syntax   AccessSpecifier delegate void delegate_name(paramater_list)



// class ABC
// {
//     public static void Invoice()
//     {
//         Console.WriteLine("Invoice method called using Delegate");
//     }

//     public static void Print1(int a, int b) { }

//     public delegate void MyShow();    // Delegate to Show method
//     public delegate void Printing();  // Delegate to Print method
//     public delegate void Admin();     // Delegate to Invoice method

//     static void Main(String[] args)
//     {
//         MyShow my = new MyShow(Show);
//         Printing my1 = new Printing(Print);
//         Admin a = new Admin(Invoice);

//         // ✅ Invoke the delegates
//         my();     // or my.Invoke();
//         my1();    // or my1.Invoke();
//         a();      // or a.Invoke();
//     }

//     public static void Show()
//     {
//         Console.WriteLine("Show method called using Delegate");
//     }

//     public static void Print()
//     {
//         Console.WriteLine("Print method called using Delegate");
//     }
// }


