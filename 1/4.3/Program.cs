//Распаковка в отдельные переменные:
var Tuple = (42, "Пример", 'A', "Строка", 123456789UL);
(int number, string word1, char symbol, string word2, ulong bigNumber) = Tuple;

Console.WriteLine(number);
Console.WriteLine(symbol);
Console.WriteLine(word2);

//Распаковка с использованием _ :
var Tuple2 = (42, "Пример", 'A', "Строка", 123456789UL);
(var num, _, var ch, _, var count) = Tuple2;

Console.WriteLine(num);
Console.WriteLine(ch);
Console.WriteLine(count);

//Распаковка в существующие переменные:
var Tuple3 = (42, "Пример", 'A', "Строка", 123456789UL);
int a;
char b;
ulong c;

(a, _, b, _, c) = Tuple3;

Console.WriteLine(a);
Console.WriteLine(b);
Console.WriteLine(c);
