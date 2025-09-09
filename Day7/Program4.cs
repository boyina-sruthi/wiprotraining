using System;
public delegate int CalculateInvoice();
public delegate void PrintInvoice(int Total);

class Admin
{
    private int TutionFees;
    private int TransportFees;

    public Admin(int tutionfees, int transportfees)
    {
        TutionFees = tutionfees;
        TransportFees = transportfees;
    }
    public int CalculateTotal()
    {
        return TutionFees + TransportFees;
    }
    public int GetTutionFeesWithDiscount()
    {
        int discount = TutionFees / 10;
        return (TutionFees - discount) + TransportFees;
    }
    public int GetOriginalTution() => TutionFees;
    public int GetTransportFees() => TransportFees;

}
class InvoicePrinter
{
    public static void PrintFullInvoice(int total)
    {
        Console.WriteLine("Full Invoice");
        Console.WriteLine($"Total Invoice (No Discount): {total}");
    }
    public static void PrintDiscountInvoice(int total)
    {
        Console.WriteLine("Discount Invoice");
        Console.WriteLine($"Total invoice(with 10% tutionfee discount): {total}");
    }
}
class Program
{
    static void Main()
    {
        Console.WriteLine("Enter Tution Fees :");
        int tution = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Enter Transport Fees : ");
        int transport = Convert.ToInt32(Console.ReadLine());

        Admin admin = new Admin(tution, transport);

        CalculateInvoice calcTotal = new CalculateInvoice(admin.CalculateTotal);
        int totalInvoice = calcTotal();

        int discountInvoice = admin.GetTutionFeesWithDiscount();

        PrintInvoice printInvoice = InvoicePrinter.PrintFullInvoice;
        printInvoice += InvoicePrinter.PrintDiscountInvoice;

        Console.WriteLine("Final Invoice");
        printInvoice(totalInvoice);
        printInvoice(discountInvoice);
    }
}