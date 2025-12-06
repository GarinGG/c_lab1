namespace Nazarenko_ISЗ_233_Dz1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1
            //Console.WriteLine("Введите 2 числа");
            //double num1 = Convert.ToInt32(Console.ReadLine());
            //double num2 = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine($"Сумма = {num1 + num2}");
            //Console.WriteLine($"Разность = {num1 - num2}");
            //Console.WriteLine($"Произведение = {num1 * num2}");
            //Console.WriteLine($"Частное = {num1 / num2}");

            //2
            //Console.WriteLine("Введите ваше имя, возраст и любимый яп");
            //string name = Console.ReadLine();
            //string age = Console.ReadLine();
            //string lang = Console.ReadLine();
            //Console.WriteLine($"Привет, {name}!");
            //Console.WriteLine($"Тебе {age} лет");
            //Console.WriteLine($"Твой любимый яп - {lang}");

            //3
            //Console.WriteLine("Введите 3 коофицента");
            //int x = 5;
            //int a = Convert.ToInt32(Console.ReadLine());
            //int b = Convert.ToInt32(Console.ReadLine());
            //int c = Convert.ToInt32(Console.ReadLine());
            //Console.WriteLine($"f({x}) = {a*(x*x)+b*x+c}");

            //4
            Console.Write("Введите ваше имя: ");
            string name = Console.ReadLine();
            Console.Write("Введите ваш возраст: ");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите ваш город: ");
            string city = Console.ReadLine();
            Console.Write("Введите ваше любимое число: ");
            int num = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите температуру в цельсиях: ");
            int degree = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("");
            Console.WriteLine("=== ПЕРСОНАЛЬНЫЙ ПРОФИЛЬ ===");
            Console.WriteLine("");
            Console.WriteLine($"Привет, {name}!");
            Console.WriteLine($"Тебе {age} лет.");
            Console.WriteLine($"В след. году тебе будет {age + 1}.");
            Console.WriteLine("");
            Console.WriteLine($"Ты живешь в городе {city}.");
            Console.WriteLine($"Твое любимое число: {num} (в квадрате: {num*num})");
            Console.WriteLine("");
            Console.WriteLine("Температура за окном");
            Console.WriteLine($"- В Цельсиях: {degree}");
            Console.WriteLine($"- В Фаренгейтах: {degree*9/5+32}");
            Console.WriteLine("");
            Console.WriteLine("=== КОНЕЦ ПРОФИЛЯ ===");

        }
    }
}
