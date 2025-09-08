string str01 = "cat";
string str02 = "dog";
string str03 = str01 + " " + str02;
Console.WriteLine(str03);
string str4 = string.Concat(str03, " ", "cow");
Console.WriteLine(str4);


string str1 = "cat";
string str2 = "dog";
string str3 = "cow";

Console.WriteLine("Исходные строки:");
Console.WriteLine($"str1: {str1}");
Console.WriteLine($"str2: {str2}");
Console.WriteLine($"str3: {str3}");
Console.WriteLine();


// 2. Копирование строки
string Copy = string.Copy(str1);
Console.WriteLine("2. Копирование строки:");
Console.WriteLine($"Оригинал: {str1}");
Console.WriteLine($"Копия: {Copy}");
Console.WriteLine();

// 3. Выделение подстроки
string Podstr = str3.Substring(0, 2); // Берем первые 2 символа
Console.WriteLine("3. Выделение подстроки:");
Console.WriteLine($"Из '{str3}' выделено: '{Podstr}'");
Console.WriteLine();

// 4. Разделение строки на слова
string sentence = "я учусь на втором курсе";
string[] words = sentence.Split(' ');
Console.WriteLine("4. Разделение строки на слова:");
Console.WriteLine($"Исходная строка: '{sentence}'");
Console.WriteLine("Слова:");
foreach (var word in words)
{
    Console.WriteLine($"- {word}");
}
Console.WriteLine();

// 5. Вставка подстроки в заданную позицию
string original = "C# программирование";
string toInsert = "объектно-ориентированное ";
string inserted = original.Insert(3, toInsert); // Вставляем после "C# "
Console.WriteLine("5. Вставка подстроки:");
Console.WriteLine($"Оригинал: '{original}'");
Console.WriteLine($"После вставки: '{inserted}'");
Console.WriteLine();

// 6. Удаление заданной подстроки
string text = "C# это очень очень интересный язык";
string toRemove = "очень ";
string removed = text.Replace(toRemove, "");
Console.WriteLine("6. Удаление подстроки:");
Console.WriteLine($"Оригинал: '{text}'");
Console.WriteLine($"После удаления '{toRemove}': '{removed}'");
Console.WriteLine();

// 7. Интерполирование строк
string name = "Анна";
int age = 18;
string language = "C#";

Console.WriteLine("7. Интерполирование строк:");
string interpolated = $"Привет! Меня зовут {name}, мне {age} лет и я изучаю {language}";
Console.WriteLine(interpolated);
