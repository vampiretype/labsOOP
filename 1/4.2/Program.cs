var Tuple = (42, "Пример", 'A', "Строка", 123456789UL);


Console.WriteLine("Полный кортеж:");
Console.WriteLine(Tuple);

Console.WriteLine("\nВыборочные элементы:");
Console.WriteLine($"1-й элемент: {Tuple.Item1}");
Console.WriteLine($"3-й элемент: {Tuple.Item3}");
Console.WriteLine($"4-й элемент: {Tuple.Item4}");
