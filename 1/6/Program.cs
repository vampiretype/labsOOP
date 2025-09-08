using System;

class Program
{
    static void Main()
    {
        // Вызов двух функций
        CheckedBigBabyTape();
        UncheckedNewlight();

        // a. Первая локальная функция — CheckedBigBabyTape
        void CheckedBigBabyTape()
        {
            try//код в котором мб будет ошибка, catch код который выполнится если будет ошибка
            {
                // b. Блок checked — проверка на переполнение
                checked
                {
                    int bigBabyTapeFlow = int.MaxValue;
                    bigBabyTapeFlow += 1; // Переполнение
                    Console.WriteLine($"Big Baby Tape flow: {bigBabyTapeFlow}");
                }
            }
            catch (OverflowException)
            {
                Console.WriteLine("сhecked: Big Baby Tape разорвал бит — переполнение int!");
            }
        }

        // Вторая локальная функция — UncheckedNewlight
        void UncheckedNewlight()
        {
            //Блок unchecked — переполнение игнорируется
            unchecked
            {
                int newlightEnergy = int.MaxValue;
                newlightEnergy += 1; // Переполнение, но без ошибки
                Console.WriteLine($"Newlight energy: {newlightEnergy} — ушёл в минус, но бит продолжает качать.");
            }
        }
    }
}

