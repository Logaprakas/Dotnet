using System;

namespace markcompare
{
    class program
    {
        static void Main()
        {
            Console.WriteLine("Enter the mumber:");
            int n = Convert.ToInt32(Console.ReadLine());
            int[] marks = new int[n];
            Console.WriteLine("enter marks:");
            for (int i=0; i<n;i++)
            {
                Console.Write("mark" + (i + 1) + ":");
                marks[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("entered mark:");
            for (int i = 0; i < n; i++) 
            {
                Console.Write(marks[i] + "");
            }
            int total = 0;
            int highest = marks[0];
            int lowest = marks[0];

            for (int i = 0; i < n; i++)
            {
                total += marks[i];

                if (marks[i] > highest)
                    highest = marks[i];

                if (marks[i] < lowest)
                    lowest = marks[i];
            }

            Console.WriteLine("\n\nTotal Marks = " + total);
            Console.WriteLine("Highest Mark = " + highest);
            Console.WriteLine("Lowest Mark = " + lowest);
        }
    }
}