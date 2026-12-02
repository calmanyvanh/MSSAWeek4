/* 
Assignment4.3.1
Write a program in C# Sharp to calculate and print the Electricity bill of a given customer. 
The customer id., name and unit consumed by the user should be taken from the keyboard and display the total amount to pay to the customer. 

The charge are as follows: (you may change the charge sheet values)


Unit - upto 199
Charge/unit @1.20

200 and above but less than 400 @1.50

400 and above but less than 600 @1.80

600 and above @2.00

If bill exceeds $400 then a surcharge of 15% will be charged.

Test Data :
1001
James
800

Expected Output :
Customer IDNO :1001
Customer Name :James
unit Consumed :800
Amount Charges @$ 2.00 per unit : 1600.00
Surcharge Amount : 240.00
Net Amount Paid By the Customer : 1840.00

*/

using System;

class Program
{
    static void Main()
    {

        Console.Write("Enter Customer ID: ");
        int customerId = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter Customer Name: ");
        string customerName = Console.ReadLine();
        Console.Write("Enter Units Consumed: ");
        int unitsConsumed = Convert.ToInt32(Console.ReadLine());

        
        double chargePerUnit;
        if (unitsConsumed < 200)
        {
            chargePerUnit = 1.20;
        }
        else if (unitsConsumed < 400)
        {
            chargePerUnit = 1.50;
        }
        else if (unitsConsumed < 600)
        {
            chargePerUnit = 1.80;
        }
        else
        {
            chargePerUnit = 2.00;
        }
        double amountCharges = unitsConsumed * chargePerUnit;

        
        double surcharge = 0;
        if (amountCharges > 400)
        {
            surcharge = amountCharges * 0.15; 
        }
        double netAmount = amountCharges + surcharge;

        
        Console.WriteLine("\nCustomer ID: " + customerId);
        Console.WriteLine("Customer Name: " + customerName);
        Console.WriteLine("Units Consumed: " + unitsConsumed);
        Console.WriteLine("Amount Charges @ $" + chargePerUnit + " per unit : " + amountCharges.ToString("F2"));
        Console.WriteLine("Surcharge Amount: " + surcharge.ToString("F2"));
        Console.WriteLine("Net Amount Paid By the Customer: " + netAmount.ToString("F2"));
    }
}