using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter Item Name: ");
        string itemName = Console.ReadLine();

        Console.WriteLine("Enter the Itemn Price: ");
        double itemPrice = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Enter Quantity: ");
        int itemQuantity = Convert.ToInt32(Console.ReadLine());

        double total = itemPrice * itemQuantity;

        double discountRate = total > 5000 ? 0.10 : 0.05;
        double discountAmount = total * discountRate;
        double finalAmount = total - discountAmount;

        Console.WriteLine("\nItem Name: " + itemName);
        Console.WriteLine("\nTotal Amount: " + total);
        Console.WriteLine("Discount: " + (discountRate * 100) + "%");
        Console.WriteLine("Final Amount: Rs. " + finalAmount);
    }
}