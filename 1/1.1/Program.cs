bool learn = true;
Console.WriteLine("Я изучаю С#?");
Console.WriteLine(learn ? "Да" : "Нет");  // output: Да
Console.WriteLine(false ? "Да" : "Нет");  // output: Нет

byte bit1 = 0;
byte bit2 = 255;
Console.WriteLine($"byte хранит целое число от {bit1} до {bit2}");


sbyte bit3 = -128;
sbyte bit4 = 127;
Console.WriteLine($"sbyte хранит целое число от {bit3} до {bit4}");


short n1 = -32768;
short n2 = 32767;
Console.WriteLine($"short хранит целое число от {n1} до {n2}");


ushort n3 = 0;
ushort n4 = 65535;
Console.WriteLine($"ushort хранит целое число от {n3} до {n4}");


int n0 = 0b101;//бинарная форма b=5
int n5 = -2147483648;
int n6 = 2147483647;
Console.WriteLine($"int хранит целое число от {n5} до {n6}");
Console.WriteLine(n0);


uint n7 = 0;
uint n8 = 4294967295;
Console.WriteLine($"uint хранит целое число от {n7} до {n8}");


long n9 = 8;
Console.WriteLine($"long занимает {n9} байт");


ulong n10 = 8;
Console.WriteLine($"ulong занимает {n10} байт");

float f = 134.45E-2f;
Console.WriteLine(f);


double d = 0.42e2;
Console.WriteLine(d);


decimal dd = 1.5E6m;
Console.WriteLine(dd);

char a = 'A';
char b = '\x5A';
Console.WriteLine(a);
Console.WriteLine(b);


nint aa = 42;
Console.WriteLine(aa);


nuint height = 185;
Console.WriteLine($"Рост мужчины {height} см");

