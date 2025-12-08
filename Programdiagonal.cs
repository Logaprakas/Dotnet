using System;

namespace DifferenceofMatrix
{
    class Program
    {
        static void Main()
        {
            int[,] matA = new int[3, 3];
            Console.WriteLine("Enter elements of 3x3 matrix:");
            for (int i = 0; i < matA.GetLength(0); i++)
            {
                for (int j = 0; j < matA.GetLength(1); j++)
                {
                    matA[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            Console.WriteLine("The matrix is:", matA);

            Console.WriteLine("Print the sum of Primary diagonal");
            int psum = 0;
            for (int i = 0; i < 3; i++)
            {
                psum += matA[i, i];
            }
            Console.WriteLine("Primary diagonal sum is: " + psum);


            Console.WriteLine("Print the sum of Secondary diagonal");
            int ssum = 0;
            int n = 2;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if ((i + j) == n)
                    {
                        ssum += matA[i, j];
                    }
                }
            }
            Console.WriteLine("Secondary diagonal sum is: " + ssum);

            int difference = Math.Abs(psum - ssum);
            Console.WriteLine("The difference between the sums of Primary and Secondary diagonal is: " + difference);
        }
    }
}
