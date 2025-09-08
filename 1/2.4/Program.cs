using System.Text;

var sb = new StringBuilder("Теплый вечер");
sb.Append("!");
sb.Insert(7, "осенний ");
sb.Insert(0, "- ");
Console.WriteLine(sb);//теплый осенний вечер

//удаляем 7 символов, начиная с 7
sb.Remove(7, 8);
Console.WriteLine(sb);//теплый вечер
