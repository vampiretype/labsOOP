double[][] numbers = new double[3][];//3 строк
numbers[0] = new double[2]; // первая строка — 2 элемента
numbers[1] = new double[3]; // вторая строка — 3 элемента
numbers[2] = new double[4];

// Ввод значений с консоли
for (int i = 0; i < numbers.Length; i++)//возвращает количество строк в массиве numbers, то есть 3
{
    Console.WriteLine($"Введите {numbers[i].Length} вещественных чисел для строки {i + 1}:");
    for (int j = 0; j < numbers[i].Length; j++)
    {
        Console.Write($"Элемент [{i}][{j}]: ");
        numbers[i][j] = double.Parse(Console.ReadLine());//преобразует строку в число типа double
    }
}

// Вывод массива
Console.WriteLine("\nВведённый массив:");
for (int i = 0; i < numbers.Length; i++)
{
    for (int j = 0; j < numbers[i].Length; j++)
    {
        Console.Write(numbers[i][j] + " ");
    }
    Console.WriteLine();
}
