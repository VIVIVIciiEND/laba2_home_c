using System.ComponentModel.Design;

namespace labatorna2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int w = int.Parse(Console.ReadLine());
            if (w == 1)
            {
                int n = int.Parse(Console.ReadLine());
                if (n % 2 == 0)
                {
                    Console.WriteLine("четное");
                }
                else
                {
                    Console.WriteLine("не четное ");
                }
            }
            else if (w == 2)
            {
                string p = Console.ReadLine();
                string p1 = Console.ReadLine();
                if (p1 == p)
                {
                    Console.WriteLine("Пароль принят");
                }
                else
                {
                    Console.WriteLine("Пароль не принят");
                }
            }
            else if (w == 3)
            {
                int number = int.Parse(Console.ReadLine());
                int a1 = number / 1000;
                int a2 = (number / 100) % 10;
                int a3 = (number / 10) % 10;
                int a4 = number % 10;
                if (a1 + a4 == a2 - a3)
                {
                    Console.WriteLine("да");
                }
                else
                {
                    Console.WriteLine("нет");
                }
            }
            else if (w == 4)
            {
                Console.WriteLine("введите возраст");
                int age = int.Parse(Console.ReadLine());
                if (age > 18)
                {
                    Console.WriteLine("доступ разрешен");
                }
                else
                {
                    Console.WriteLine("достпу запрещен");
                }

            }
            else if (w == 5)
            {
                Console.WriteLine("введите первое число");
                int number1 = int.Parse(Console.ReadLine());
                Console.WriteLine("введите второе число");
                int number2 = int.Parse(Console.ReadLine());
                if (number1 > number2)
                {
                    Console.WriteLine($"наименьшее чило : {number2}");
                }
                else if (number2 == number1)
                {
                    Console.WriteLine("числа равны ");

                }
                else
                {
                    Console.WriteLine($"наименьшее чило : {number1}");
                }

            }
            else if (w == 8)
            {
                int a = int.Parse(Console.ReadLine());
                int b = int.Parse(Console.ReadLine());
                string s = Console.ReadLine().ToLower();
                switch (s)
                {
                    case "сложение":
                        Console.WriteLine($"{a}+{b}={a + b}");
                        break;
                    case "вычитание":
                        Console.WriteLine($"{a}-{b}={a - b}");
                        break;
                    case "умножение":
                        Console.WriteLine($"{a}*{b}={a * b}");
                        break;
                    case "деление":
                        Console.WriteLine($"{a}/{b}={a / b}");
                        break;

                }

            }
            else if (w == 7)
            {
                int a = int.Parse(Console.ReadLine());
                Console.WriteLine(a switch
                {
                    1 => "понедельник",
                    2 => "вторник",
                    3 => "среда",
                    4 => "четверг",
                    5 => "пятница",
                    6 => "суббота",
                    7 => "воскресенье",
                });
            }
            else if (w == 6)
            {
                int a = int.Parse(Console.ReadLine());
                int b = int.Parse(Console.ReadLine());
                string s = Console.ReadLine().ToLower();
                if (s == "сложение") { Console.WriteLine($"{a}+{b}={a + b}"); }
                else if (s == "вычитание") { Console.WriteLine($"{a}-{b}={a - b}"); }
                else if (s == "умножение") { Console.WriteLine($"{a}*{b}={a * b}"); }
                else if (s == "деление") { Console.WriteLine($"{a}/{b}={a / b}"); }
            }
            else if (w == 9)
            {
                int a = int.Parse(Console.ReadLine());
                Console.WriteLine(a switch
                {
                    1 => "легкий",
                    2 => "средний",
                    3 => "сложный",
                });
            }
            else if (w == 10)
            {
                //static int health = 100; // начальное значение хп
                //static void Main(string[] args) // запуск программы 
                //{
                //    Console.WriteLine($"Здоровье персонажа: {health}"); // вывод текста с изначальным хп
                //    TakeDamage(30); // вызывает метод и передает число
                //}
                //static void TakeDamage(int damage) // запуск метода
                //{
                //    health -= damage; // вычание из начального хп урон 
                //    Console.WriteLine($"Персонаж получил {damage} урона. Текущее здоровье {health}"); // вывод 
                //}

            }
            else if (w == 11)
            {
                string s = Console.ReadLine().ToLower();
                Console.WriteLine(s switch
                {
                    "воин" => "ближним бойцом",
                    "маг" => "дальнобойщиком",
                    "разбойник" => "ближним бойцом",
                    "паладин" => "ближним бойцом",
                    "варвар" => "ближним бойцом",
                    "охотник" => "дальнобойщиком",
                    "друид" => "универсалом",
                    "жрец" => "дальнобойщиком"
                });
            }
            else if (w == 12)
            {
                int a = int.Parse(Console.ReadLine());
                int b = int.Parse(Console.ReadLine());
                int c = int.Parse(Console.ReadLine());
                int d = 0;
                if (a > 0)
                {
                    d += a;
                }
                if (b > 0)
                {
                    d += b;
                }
                if (c > 0)
                {
                    d += c;
                }
                Console.WriteLine(d);
            }
            else if (w == 13)
            {
                Console.WriteLine("Ввеберите путь (A или B)");
                string a = Console.ReadLine().ToLower();
                if (a == "a")
                {
                    Console.Write("Отгадайте загатку -\"Кто не дышит, но живет; хоть не нужно — много пьет; и в \r\nжизни, и в смерти тело как лед\" :");
                    string answer = Console.ReadLine().ToLower();
                    if (answer == "рыба")
                    {
                        Console.WriteLine("проход открыт");
                    }
                    else
                    {
                        Console.WriteLine("ОЙ ОЙ,ПОПРОБУЙТЕ ЕЩЕ РАЗ!");
                    }
                }
                else if (a == "b")
                {
                    Console.Write(" выберите дверь ( 1 или 2 ):");
                    int number = int.Parse(Console.ReadLine());
                    if (number == 1)
                    {
                        Console.WriteLine("ЭТО ЖЕ ВАНПИС!");
                    }
                    else if (number == 2)
                    {
                        Console.WriteLine("ОЙ  ОЙ , ПОПРОБУЙТЕ ЕЩЕ РАЗ!");
                    }
                }

            }
        }


    }
}

