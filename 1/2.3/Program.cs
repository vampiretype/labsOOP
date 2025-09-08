// 1. Пустая строка
string pystaya = string.Empty; // или ""

// 2. Null строка
string nullString = null;

// 3. Обычная строка для сравнения
string normalString = "Hello World";

Console.WriteLine("работы со строками:");
Console.WriteLine();

// Проверка с помощью string.IsNullOrEmpty
Console.WriteLine("1. Проверка с помощью string.IsNullOrEmpty:");
Console.WriteLine($"Пустая строка: {string.IsNullOrEmpty(pystaya)}");
Console.WriteLine($"Null строка: {string.IsNullOrEmpty(nullString)}");
Console.WriteLine($"Обычная строка: {string.IsNullOrEmpty(normalString)}");
Console.WriteLine();
