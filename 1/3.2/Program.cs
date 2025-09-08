// Создаем одномерный массив строк
string[] fruits = { "яблоко", "банан", "апельсин", "виноград", "киви" };

// Выводим содержимое массива
Console.WriteLine("Содержимое массива:");
for (int i = 0; i < fruits.Length; i++)
{
    Console.WriteLine($"{i}. {fruits[i]}");
}

// Выводим длину массива
Console.WriteLine($"\nДлина массива: {fruits.Length}");

// Меняем произвольный элемент
Console.Write("\nВведи номер элемента для замены (0-4): ");
int position = int.Parse(Console.ReadLine());

Console.Write("Введите новое значение: ");
string newValue = Console.ReadLine();

// Проверяем, что позиция правильная
if (position >= 0 && position < fruits.Length)
{
    fruits[position] = newValue;
    Console.WriteLine("\nЭлемент успешно изменен!");
}
else
{
    Console.WriteLine("Ошибка! Неверный номер элемента.");
    return;
}

// Выводим обновленный массив
Console.WriteLine("\nОбновленный массив:");
for (int i = 0; i < fruits.Length; i++)
{
    Console.WriteLine($"{i}. {fruits[i]}");
}
