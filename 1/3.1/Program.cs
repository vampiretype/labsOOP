// создаем двумерный массив
int[,] matrix = {
 {1, 2, 3},
{4, 5, 6},
{7, 8, 9}
};

// выводим матрицу
Console.WriteLine("Матрица:");
for (int i = 0; i < 3; i++)//строки
{
    for (int j = 0; j < 3; j++)
    {
        Console.Write(matrix[i, j] + " ");
    }
    Console.WriteLine(); // новая строка
}
