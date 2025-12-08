using System;

class SalesAnalyzer
{
    static void Main()
    {
        Console.Write("Enter number of days in the month: ");
        int n = int.Parse(Console.ReadLine());

        int[] sales = new int[n];

        Console.WriteLine("\nEnter sales for each day:");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Day {i + 1}: ");
            sales[i] = int.Parse(Console.ReadLine());
        }

        int[] backup = new int[n];
        Array.Copy(sales, backup, n);

        Console.WriteLine("\nOriginal Sales Data:");
        foreach (int s in sales) Console.Write(s + " ");

        int[] sortedSales = new int[n];
        Array.Copy(sales, sortedSales, n);
        Array.Sort(sortedSales);

        Console.WriteLine("\n\nSorted Sales Data:");
        foreach (int s in sortedSales) Console.Write(s + " ");

        int total = 0;
        foreach (int s in sales) total += s;

        int highest = sortedSales[n - 1];
        int lowest = sortedSales[0];

        Console.WriteLine("\n\nSummary Statistics:");
        Console.WriteLine($"Total Sales: {total}");
        Console.WriteLine($"Highest Single-Day Sales: {highest}");
        Console.WriteLine($"Lowest Single-Day Sales: {lowest}");

        Console.Write("\nEnter a sales value to search: ");
        int searchValue = int.Parse(Console.ReadLine());

        bool exists = Array.Exists(sales, x => x == searchValue);

        if (exists)
            Console.WriteLine($"{searchValue} exists in the data.");
        else
            Console.WriteLine($"{searchValue} does NOT exist in the data.");

        Console.WriteLine("\nEnter another set of sales data to compare:");

        int[] compareData = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Day {i + 1}: ");
            compareData[i] = int.Parse(Console.ReadLine());
        }

        bool areEqual = true;
        for (int i = 0; i < n; i++)
        {
            if (sales[i] != compareData[i])
            {
                areEqual = false;
                break;
            }
        }

        if (areEqual)
            Console.WriteLine("\nBoth sales datasets are EQUAL.");
        else
            Console.WriteLine("\nBoth sales datasets are NOT equal.");
    }
}

