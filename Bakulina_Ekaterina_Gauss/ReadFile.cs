using System;

namespace Bakulina_Ekaterina_Gauss
{
    internal static class ReadFile
    {
        internal static double[,] GetMatrix(string pathfile)
        {
            if (!File.Exists(pathfile))
                throw new ArgumentException($"Файл {pathfile} не найден!");

            string[] lines = File.ReadAllLines(pathfile);

            int maxN = 0;

            foreach (string line in lines)
            {
                int varNumber = 0;

                //Первое вхождение х
                int index = line.IndexOf('x');

                while (index != -1)
                {
                    string numStr = string.Empty;
                    int currentPos = index + 1;

                    while (currentPos < line.Length && char.IsDigit(line[currentPos]))
                    {
                        numStr += line[currentPos];
                        currentPos++;
                    }

                    if (numStr != string.Empty)
                    {
                        varNumber = int.Parse(numStr);
                        maxN = maxN > varNumber ? maxN : varNumber;
                    }

                    //Смещаем поиск 
                    index = line.IndexOf('x', index + 1);
                }
            }

            //Создаем матрицу коэффициентов
            double[,] matrixA = new double[lines.Length, maxN + 1];

            for (int i = 0; i < lines.Length; i++)
            {
                string cleanLine = lines[i].Replace(" ", "");
                string[] newLine = cleanLine.Split('=');
                string fullExpression = newLine[0] + "-" + newLine[1];

                fullExpression = fullExpression.Replace("-", "+-");
                if (fullExpression.StartsWith("+"))
                    fullExpression = fullExpression.Substring(1);
                string[] items = fullExpression.Split('+');
                double freeItem = 0;

                foreach (string item in items)
                {
                    if (item.Contains("x"))
                    {
                        int xPos = item.IndexOf('x');
                        string varStr = item.Substring(xPos + 1);
                        int varIndex = int.Parse(varStr) - 1;

                        string coefStr = item.Substring(0, xPos);
                        double coefficient;

                        if (coefStr == "")
                            coefficient = 1;
                        else if (coefStr == "-")
                            coefficient = -1;
                        else
                            coefficient = double.Parse(coefStr);

                        matrixA[i, varIndex] = coefficient;
                    }
                    else
                    {
                        freeItem += double.Parse(item);
                    }
                }
                matrixA[i, maxN] = - freeItem;
            }
            return matrixA;
        }
    }
}
