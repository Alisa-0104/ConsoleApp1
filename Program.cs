using System;

namespace ПростаяПрограмма
{
    class Program
    {
        static void Main(string[] args)
        {
            // Приветствие
            Console.WriteLine("Добро пожаловать в простую программу!");
            Console.WriteLine("Давайте познакомимся.");

            // Запрос имени
            Console.Write("Введите ваше имя: ");
            string имя = Console.ReadLine();

            // Запрос возраста
            Console.Write("Сколько вам лет? ");
            string возрастСтрока = Console.ReadLine();
            int возраст = 0;
            if (int.TryParse(возрастСтрока, out возраст))
            {
                // Возраст успешно прочитан
            }
            else
            {
                Console.WriteLine("Некорректный возраст. Будем считать, что вам 18.");
                возраст = 18;
            }

            // Запрос любимого цвета
            Console.Write("Какой ваш любимый цвет? ");
            string цвет = Console.ReadLine();

            // Вывод собранной информации
            Console.WriteLine();
            Console.WriteLine("Спасибо за информацию!");
            Console.WriteLine($"Имя: {имя}");
            Console.WriteLine($"Возраст: {возраст} лет");
            Console.WriteLine($"Любимый цвет: {цвет}");

            // Небольшой комментарий в зависимости от возраста
            if (возраст < 18)
            {
                Console.WriteLine("Вы ещё школьник — учитесь хорошо!");
            }
            else if (возраст >= 18 && возраст <= 30)
            {
                Console.WriteLine("Вы в самом расцвете сил — всё впереди!");
            }
            else
            {
                Console.WriteLine("У вас уже есть жизненный опыт — это ценно!");
            }

            // Прощание
            Console.WriteLine();
            Console.WriteLine($"Пока, {имя}! Надеюсь, вам понравилась программа.");
            Console.WriteLine("Нажмите любую клавишу, чтобы выйти...");
            Console.ReadKey();
        }
    }
}
