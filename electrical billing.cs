using System;

namespace EnergyTechBilling
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number of consumers: ");
            int N = int.Parse(Console.ReadLine());

            double totalRevenue = 0;
            double highestBill = 0;
            string highestBillConsumer = "";

            int domesticCount = 0;
            int commercialCount = 0;

            for (int i = 0; i < N; i++)
            {
                Console.WriteLine($"\n--- Consumer {i + 1} ---");

                Console.Write("Consumer ID: ");
                string id = Console.ReadLine();

                Console.Write("Units Consumed: ");
                int units = int.Parse(Console.ReadLine());

                Console.Write("Connection Type (1=Domestic, 2=Commercial): ");
                int typeCode = int.Parse(Console.ReadLine());

                string typeText = (typeCode == 1) ? "Domestic" : "Commercial";

                if (typeCode == 1) domesticCount++;
                else commercialCount++;

                double baseCharge = 0;

                if (typeCode == 1)    
                {
                    if (units <= 100) baseCharge = units * 1.50;
                    else if (units <= 300) baseCharge = units * 2.50;
                    else baseCharge = units * 4.00;
                }
                else                 
                {
                    if (units <= 200) baseCharge = units * 5.00;
                    else if (units <= 500) baseCharge = units * 6.50;
                    else baseCharge = units * 8.00;
                }

                double surcharge = baseCharge * 0.03;

                double penalty = (units > 500) ? 200 : 0;

                double totalBeforeDiscount = baseCharge + surcharge + penalty;

                double discount = (totalBeforeDiscount > 2000) ? totalBeforeDiscount * 0.05 : 0;

                double finalBill = totalBeforeDiscount - discount;

                totalRevenue += finalBill;

                if (finalBill > highestBill)
                {
                    highestBill = finalBill;
                    highestBillConsumer = id;
                }

                Console.WriteLine($"\n{id}  {typeText}");
                Console.WriteLine($"Units: {units}");
                Console.WriteLine($"Base Charge: ₹{baseCharge:F2}");
                Console.WriteLine($"Surcharge (3%): ₹{surcharge:F2}");
                Console.WriteLine($"Penalty: ₹{penalty:F2}");
                Console.WriteLine($"Discount: ₹{discount:F2}");
                Console.WriteLine($"Final Bill: ₹{finalBill:F2}");
            }


            Console.WriteLine("\n\n--- Monthly Summary Report ---");
            Console.WriteLine($"Total Consumers: {N}");
            Console.WriteLine($"Total Revenue: ₹{totalRevenue:F2}");
            Console.WriteLine($"Highest Bill: {highestBillConsumer} ₹{highestBill:F2}");
            Console.WriteLine($"Domestic: {domesticCount}  Commercial: {commercialCount}");
        }
    }
}
