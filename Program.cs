using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PROJECT_ONE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ask user for their details//
            Console.Write("Please enter your name: ");
            string sName = Console.ReadLine();
            Console.Write("Please enter your city: ");
            string sCity = Console.ReadLine();
            //ask user for order details//
            Console.Write("How many hoodies would you like to order? ");
            int iHoodies = int.Parse(Console.ReadLine());
            Console.Clear();
            //calculate total cost//
            decimal dVatRate = 0.15m;
            decimal dTotalCost = (decimal)(iHoodies * 149.99);
            decimal dVAT = dTotalCost * dVatRate;
            decimal dTotalCostWithVAT = dTotalCost + dVAT;
            //display order reciept//
            Console.WriteLine("===========================");
            Console.WriteLine("     HOODIE SHOP RECEIPT");
            Console.WriteLine("===========================");
            Console.WriteLine("Customer : " + sName);
            Console.WriteLine("City     : " + sCity);
            Console.WriteLine("---------------------------");
            Console.WriteLine("Hoodies  : " + iHoodies);
            Console.WriteLine("Unit Price  : R149.99");
            Console.WriteLine("Total Cost  : R" + dTotalCost.ToString("F2"));
            Console.WriteLine("VAT (15%)   : R" + dVAT.ToString("F2"));
            Console.WriteLine("---------------------------");
            decimal dAmountdue;
            if (dTotalCostWithVAT > 1500) 
            {
                decimal dDiscount = 0.2m;
                dAmountdue = (dTotalCostWithVAT) - (dTotalCostWithVAT * dDiscount);
                Console.WriteLine("Amount Due   : R" + dTotalCostWithVAT.ToString("F2"));
                Console.WriteLine("Discount     : 20%");
                Console.WriteLine("Final total    : R" + dAmountdue.ToString("F2"));
            }
            else if (dTotalCostWithVAT > 750 && dTotalCostWithVAT < 1500)
            {
                decimal dDiscount = 0.1m;
                dAmountdue = (dTotalCostWithVAT) - (dTotalCostWithVAT * dDiscount);
                Console.WriteLine("Amount Due   : R" + dTotalCostWithVAT.ToString("F2"));
                Console.WriteLine("Discount     : 10%");
                Console.WriteLine("Final total    : R" + dAmountdue.ToString("F2"));
            }
            else
            {
                decimal dDiscount = 0m;
                dAmountdue = (dTotalCostWithVAT) - (dTotalCostWithVAT * dDiscount);
                Console.WriteLine("Amount Due   : R" + dTotalCostWithVAT.ToString("F2"));
                Console.WriteLine("Discount     : 0%");
                Console.WriteLine("Final total    : R" + dAmountdue.ToString("F2"));
            }
            Console.WriteLine("===========================");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
