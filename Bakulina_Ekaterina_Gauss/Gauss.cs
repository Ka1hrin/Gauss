using System;

namespace Bakulina_Ekaterina_Gauss
{
    internal static class Gauss
    {
        /// <summary>
        /// Напечатать текущую матрицу
        /// </summary>
        private static void PrintMatrix(double[,] matrix)
        {
            Console.WriteLine("Текущая матрица: ");
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write($"{matrix[i, j],8:F2} ");
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        /// <summary>
        /// Получаем верхнюю треугольную матрицу
        /// </summary>
        public static double[,] GetTriangleMatrix(double[,] matrix)
        {
            //Первый внешний цикл идет по всем строкам
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                double a11 = matrix[i, i];

                if (a11 == 0)
                {
                    bool found = false;

                    //Создаем цикл, который идет по строкам после i
                    for (int e = i + 1; e < matrix.GetLength(0); e++)
                    {
                        //Помним, что на диагонали оба индекса равны i
                        if (matrix[e, i] != 0)
                        {
                            for (int j = 0; j < matrix.GetLength(1); j++)
                            {
                                double item = matrix[i, j];
                                matrix[i, j] = matrix[e, j];
                                matrix[e, j] = item;
                            }
                            a11 = matrix[i, i];
                            found = true;
                            break;
                        }
                    }
                    if (!found)
                    {
                        Console.WriteLine("Система не имеет единственного решения (вырожденная).");
                        return null;
                    }
                }

                PrintMatrix(matrix);

                //идем по строке i и делим ее на диагональный элемент
                for (int j = i; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] = matrix[i, j] / a11;
                }
                Console.WriteLine($"Строку {i + 1} поделили на {a11}");

                PrintMatrix(matrix);

                //Идем по всем нижним строкам. k - нижняя строка
                for (int k = i + 1; k < matrix.GetLength(0); k++)
                {
                    //коэффициент, который хотим обнулить
                    double a21 = matrix[k, i];

                    //идем по всем столбцам и вычитаем
                    for (int j = i; j < matrix.GetLength(1); j++)
                    {
                        matrix[k, j] = matrix[k, j] - a21 * matrix[i, j];
                    }
                    Console.WriteLine($"Вычитаем из строки {k + 1} строку {i + 1}, умноженную на {a21}");

                    PrintMatrix(matrix);
                }
            }
            return matrix;
        }

        /// <summary>
        /// Ищем х
        /// </summary>
        public static double[] GetX(double[,] matrix)
        {
            Console.Write("Корни: ");
            int n = matrix.GetLength(1) - 1;
            double[] xArrray = new double[matrix.GetLength(1) - 1];

            Console.WriteLine("\nОбратный ход: ");

            for (int i = matrix.GetLength(0) - 1; i >= 0; i--)
            {
                double sum = 0;

                for (int j = i + 1; j < n; j++)
                {
                    sum += matrix[i, j] * xArrray[j];
                }

                xArrray[i] = (matrix[i, n] - sum) / matrix[i, i];

                Console.Write($"x{i + 1} = {xArrray[i]} ");
            }
            return xArrray;
        }

        public static void CheckGauss(double[,] matrix, double[] xArray)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                double sum = 0;

                for (int j = 0; j < matrix.GetLength(1) - 1; j++)
                {
                    sum += xArray[j] * matrix[i, j];
                }

                double b = matrix[i, matrix.GetLength(1) - 1];

                double diff = sum - b;

                Console.WriteLine($"\nУравнение {i + 1}: Сумма = {sum:F4}, b = {b:F4}");

                if (Math.Abs(diff) > 0.001)
                {
                    Console.WriteLine("Внимание! Разница слишком большая. Возможно, решение неверно.");
                }
            }
        }
    }
}
