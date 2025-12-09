using System;

double[,] matrix = new double[7, 7];

Console.WriteLine("Введите элементы матрицы 7x7 построчно (через пробел):");
for (int i = 0; i < 7; i++)
{
    string[] rowInput = Console.ReadLine().Split(' ');
    for (int j = 0; j < 7; j++)
    {
        matrix[i, j] = double.Parse(rowInput[j]);
    }
}

double sumBelowDiagonal = 0.0;

for (int i = 1; i < 7; i++)
{
    for (int j = 0; j < i; j++)
    {
        sumBelowDiagonal += matrix[i, j];
    }
}

Console.WriteLine($"\nСумма элементов под главной диагональю: {sumBelowDiagonal}");