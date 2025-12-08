using System;

namespace rowcolumn
{
    class program
    {
        static void Main()
        {

            int[,] matA = new int[3, 3];
            Console.WriteLine("enter the matrix of the rowcolumn");
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    matA[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            Console.WriteLine("the matrix:");
           
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(matA[i, j] + " ");
                }
                Console.WriteLine();
            }


            Console.WriteLine("Transpose Matrix is:");
            for (int j = 0; j < 3; j++)
            {
                for (int i = 0; i < 3; i++)
                {
                    Console.Write(matA[i, j] + " ");
                }
                Console.WriteLine();

            }

        }
    }
}