using System;
using System.IO; 

namespace Bakulina_Ekaterina_Gauss
{
    internal class Program
    {
        private static void Main()
        {
            using (StreamWriter sw = new StreamWriter("output.txt"))
            {
                Console.SetOut(sw);

                string ex1 = "input/ex01.txt";
                string ex2 = "input/ex02.txt";
                string ex3 = "input/ex03.txt";
                string ex4 = "input/ex04.txt";
                string ex5 = "input/ex05.txt";
                string ex6 = "input/ex06.txt";
                string ex7 = "input/ex07.txt";
                string ex8 = "input/ex08.txt";

                double[,] matrix1 = ReadFile.GetMatrix(ex1);
                double[,] originalMatrix = (double[,])matrix1.Clone(); 

                Console.WriteLine("--- Исходная матрица ---");
                for (int i = 0; i < matrix1.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix1.GetLength(1); j++)
                    {
                        Console.Write($"{matrix1[i, j]:F2}\t");
                    }
                    Console.WriteLine();
                }

                double[,] newMatrix1 = Gauss.GetTriangleMatrix(matrix1);

                if (newMatrix1 == null)
                {
                    Console.WriteLine("Программа завершена, так как система вырождена.");
                    return; 
                }

                double[] xArray = Gauss.GetX(newMatrix1);
                Gauss.CheckGauss(originalMatrix, xArray); 
            } 
        }
    }
}