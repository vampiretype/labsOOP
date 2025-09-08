using System;

class Program
{
    static void Main()
    {
        // массив очков, набранных игроком на разных картах роблокса
        int[] robloxScores = { 150, 300, 220, 180 };
        string mapName = "Blox Fruits";

        // вызов локальной функции
        var result = AnalyzeRobloxMap(robloxScores, mapName);

        // вывод результата
        Console.WriteLine($"Максимальное очко: {result.max}");
        Console.WriteLine($"Минимальное очко: {result.min}");
        Console.WriteLine($"Сумма очков: {result.sum}");
        Console.WriteLine($"Первая буква карты: {result.firstLetter}");

        // локальная функция
        (int max, int min, int sum, char firstLetter) AnalyzeRobloxMap(int[] scores, string map)
        {
            int max = scores[0];
            int min = scores[0];
            int sum = 0;

            foreach (int score in scores)
            {
                if (score > max) max = score;
                if (score < min) min = score;
                sum += score;
            }

            char firstLetter = map.Length > 0 ? map[0] : '_';
            return (max, min, sum, firstLetter);
        }
    }
}
