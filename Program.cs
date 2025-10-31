using System;
using System.Text;  // Encoding.UTF8

namespace C_Sharp_17_years_later
{
    internal class Program
    {
        // 6. Написати програму, яка переводить кілометри в сухопутні і
        // морські милі.
        static void ConvertKilometersToMiles()
        {
            Console.WriteLine("\tЗАВДАННЯ 6\n");

            // https://uk.wikipedia.org/wiki/%D0%9C%D0%B8%D0%BB%D1%8F
            // 1 миля (статутна) = 1760 ярдів = 5280 футів = 1609,344 м
            const float KM_PER_STATUT_MILE = 1.609344f;
            // 1 морська миля (чверть) = 1852 м
            const float KM_PER_NAUTICAL_MILE = 1.852f;

            Console.Write("Скільки кілометрів? ");
            string? input = Console.ReadLine();
            // https://learn.microsoft.com/en-us/dotnet/csharp/nullable-references

            if (!float.TryParse(input, out float kilometers) || kilometers < 0)
            // https://learn.microsoft.com/en-us/dotnet/api/system.single.tryparse?view=net-9.0
            // https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/method-parameters#out-parameter-modifier
            {
                Console.WriteLine(kilometers < 0
                    ? "Від'ємна відстань? Це вже магія, капітане!"
                    : "Йо-хо-хо, і пляшка рому!");
                return;
            }

            // float kilometers = float.Parse(Console.ReadLine());
            // CS8604 Возможно, аргумент-ссылка, допускающий значение
            // NULL, для параметра "s" в "float float.Parse(string s)".

            float statutMiles = kilometers / KM_PER_STATUT_MILE;
            float nauticalMiles = kilometers / KM_PER_NAUTICAL_MILE;

            Console.WriteLine($"Пане штурмане, {kilometers:F3} km = " +
                $"{nauticalMiles:F3} nmi = {statutMiles:F3} mi.");
        }


        // 8. Написати програму, яка переводить вказану кількість градусів
        // за Цельсієм в градуси за шкалою Фаренгейта. Потім реалізувати
        // переклад з градусів за Фаренгейтом в градуси за Цельсієм.
        static void TemperatureConversion()
        {
            Console.WriteLine("\n\tЗАВДАННЯ 8\n");
            Console.WriteLine("Будь ласка, введіть температуру.");
            Console.Write("Через пробіл введіть літерне позначення " +
                "градусів Цельсія C або Фаренгейта F: ");

            // Повертає string? (nullable), тому !. — null-forgiving operator
            // https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/null-forgiving
            var inputParts = Console.ReadLine()!.Split();
            // https://learn.microsoft.com/en-us/dotnet/api/system.string.split?view=net-9.0

            float temperature = float.Parse(inputParts[0]);
            // https://learn.microsoft.com/en-us/dotnet/api/system.single.parse?view=net-9.0
            string scale = inputParts[1].ToUpper();
            // https://learn.microsoft.com/en-us/dotnet/api/system.string.toupper?view=net-9.0

            if (scale == "C")
            {
                float fahrenheit = 32f + temperature * 9f / 5f;
                Console.WriteLine($"Температура в градусах Фаренгейта: " +
                    $"{fahrenheit:F2}");
                Console.WriteLine($"{temperature:F2} °C = {fahrenheit:F2} °F");
            }
            else if (scale == "F")
            {
                float celsius = (temperature - 32f) * 5f / 9f;
                Console.WriteLine($"Температура в градусах Цельсія: " +
                    $"{celsius:F2}");
                Console.WriteLine($"{temperature:F2} °F = {celsius:F2} °C");
            }
            // Використовуємо f-суфікс, щоб уникнути цілочисельного ділення
            // https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/floating-point-numeric-types
            else
            {
                Console.WriteLine("Невідома температурна шкала!");
            }
        }


        // 2. Написати програму, яка знаходить корінь лінійного рівняння
        // ax + b = 0.
        static void SolveLinearEquation()
        {
            Console.WriteLine("\n\tЗАВДАННЯ 2\n");
            Console.Write("Введіть коефіцієнти a і b через пробіл: ");

            // Зчитуємо весь рядок вводу та розбиваємо його на масив за
            // пробілами. Використовуємо ! (null-forgiving), бо знаємо,
            // що ReadLine() не поверне null при нормальному вводі.
            string[] coefficients = Console.ReadLine()!.Split();

            // Перевіряємо, чи можна перетворити перше та друге значення на
            // double. Якщо хоча б одне не є числом — TryParse поверне false.
            if (!double.TryParse(coefficients[0], out double a) ||
                !double.TryParse(coefficients[1], out double b))
            {
                Console.WriteLine("Помилка: введено некоректні числа!");
                return;
            }

            if (a == 0)
            {
                if (b == 0)
                    Console.WriteLine("Рівняння має безліч коренів (0 = 0).");
                else
                    Console.WriteLine("Рівняння не має коренів (0 = b ≠ 0).");
            }
            else
            {
                double x = -b / a;
                Console.WriteLine($"Корінь рівняння {a}x + {b} = 0 : x = {x}");
            }
        }


        // 3. Користувач вводить число і степінь. Програма обчислює
        // вказаний степінь цього числа (придатна функція pow).
        static void PowerCalculation()
        {
            Console.WriteLine("\n\tЗАВДАННЯ 3\n");
            Console.Write("Введіть число і степінь через пробіл: ");

            string[] input = Console.ReadLine()!.Split();
            double number = double.Parse(input[0]);
            double exponent = double.Parse(input[1]);

            // decimal power = Math.Pow(number, exponent);
            // CS1503 не удается преобразовать из "decimal" в "double".
            double power = Math.Pow(number, exponent);
            Console.WriteLine($"{number}^{exponent} = {power}");
        }

        static void Main()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            ConvertKilometersToMiles();
            TemperatureConversion();
            SolveLinearEquation();
            PowerCalculation();
        }
    }
}