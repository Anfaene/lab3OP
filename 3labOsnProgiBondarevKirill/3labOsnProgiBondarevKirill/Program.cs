using System;
using System.Diagnostics;

namespace OPlab3BondarevKirill
{
    class Program
    {
        static int n;
        public static double ProverkaChisel()
        {
            double a;
            while (!double.TryParse(Console.ReadLine(), out a)) Console.WriteLine("Ошибка! Нужно ввести ЧИСЛО. Попробуйте снова.");
            return a;
        }

        public static double ProverkaChiselInt()
        {
            int a;
            while (!int.TryParse(Console.ReadLine(), out a)) Console.WriteLine("Ошибка! Нужно ввести ЧИСЛО. Попробуйте снова.");
            return a;
        }

        public static double LogicaPoVichisleniuZnacheniyaFunczii(double a)
        {
            const double PI = Math.PI;
            const double E = Math.E;
            a = a* PI / 180;

            double chislitel = (Math.Sin(a) + Math.Tan(2 * a));
            double znamenatel = ((Math.Sqrt(Math.Log(Math.Pow(E, 2), 3))));
            double virazhenie = (chislitel / znamenatel);
            return virazhenie;
        }

        public static void LogicaIgriUgadayka(double virazhenie)
        {
            double userResult;


            for (byte i = 3; i > 0; i--)
            {
                Console.WriteLine($"Осталось {i} попыток");
                Console.WriteLine("Введи предполагаемый результат (с 2-мя знаками после запятой): ");
                while (!double.TryParse(Console.ReadLine(), out userResult)) Console.Write("Введи предполагаемый результат (с 2-мя знаками после запятой): ");

                if (Math.Round(virazhenie, 2) == Math.Round(userResult, 2))
                {
                    Console.WriteLine("Верно");
                    i = 1;
                }
                else
                {
                    Console.WriteLine("Неверно");
                }
            }
            Console.WriteLine($"Правильный ответ: {virazhenie:F2}");
        }
        public static void OtgadayOtvet()
        {
            Console.WriteLine("Вы выбрали действие 1");
            {
                double a;
                double virazhenie;

                Console.Write("Введите число: ");
                a = ProverkaChisel();
                virazhenie = LogicaPoVichisleniuZnacheniyaFunczii(a);

                LogicaIgriUgadayka(virazhenie);

                Console.WriteLine("Нажмите любую клавишу, чтобы вернуться в меню...");
                Console.ReadKey();
            }
        }

        public static void ObAvtore()
        {
            Console.WriteLine("Вы выбрали действие 2\nФИО автора: Бондарев Кирилл Вячеславович\nГруппа: 6102-090301D (2 группа ИВТ, 1 курс)\n");
            Console.WriteLine("Нажмите любую клавишу, чтобы вернуться в меню...");
            Console.ReadKey();
        }

        public static bool Vihod()
        {
            bool inExit = true;
            Console.WriteLine("Выход из программы\nВы уверены, что хотите выйти ?\nНажмите Д, чтобы ВЫЙТИ\nНажмите Н, чтобы ОСТАТЬСЯ");
            while (inExit)
            {
                string input = Console.ReadLine()?.ToLower();
                if (input == "д")
                {
                    return true;
                }
                else if (input == "н")
                {
                    Console.WriteLine("Продолжаем работу!\n");
                    return false;
                }
                else
                {
                    Console.WriteLine("Неизвестный ввод. Пожалуйста, ведите 'д' или 'н'.");
                }
            }
            return false;
        }

        public static int[] VvodRazmeraMassiva()
        {
            Console.WriteLine("Введите размер массива (от 1 до 10)");
            while (!int.TryParse(Console.ReadLine(), out n ) || n <= 0 || n > 10) Console.Write("Введите ЦЕЛОЕ ЧИСЛО, большее 1 до 10\n");
            int[] newArray = new int[n];
            return newArray;
        }

        public static int[] ArrayRandom(int[] a, int g)
        {
            Random rnd = new Random();
            for (int i = 0; i < g; i++)
                a[i] = rnd.Next(g+1);
            return a;
        }

        public static int[] NewArray(int[] a)
        {
            int[] copyArray = new int[a.Length];
            for (int i = 0;  i < a.Length; i++)
            {
                copyArray[i] = a[i];
            }
            return copyArray;
        }

        public static void VivodArray(int[] array, string message)
        {
            Console.WriteLine(message);
            foreach (int item in array)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine("\n");
        }

        public static int[] BubbleSort(int[] array)
        {
            int[] sortedArray = NewArray(array);
            int temp;
            for (int i = 0; i < sortedArray.Length - 1; i++)
            {
                for (int j = 0; j < sortedArray.Length - i - 1; j++)
                {
                    if (sortedArray[j] > sortedArray[j + 1])
                    {
                        temp = sortedArray[j];
                        sortedArray[j] = sortedArray[j + 1];
                        sortedArray[j + 1] = temp;
                    }
                }
            }
            return sortedArray;
        }

        public static int[] SelectionSort(int[] array)
        {
            int[] sortedArray = NewArray(array);
            for (int i = 0; i < sortedArray.Length - 1; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < sortedArray.Length; j++)
                {
                    if (sortedArray[j] < sortedArray[minIndex])
                    {
                        minIndex = j;
                    }
                }
                int temp = sortedArray[minIndex];
                sortedArray[minIndex] = sortedArray[i];
                sortedArray[i] = temp;
            }
            return sortedArray;
        }

        public static void Game()
        {
            Console.WriteLine("Вы выбрали действие 5");
            byte taskNum = 1;
            char[] operators = { '+', '-', '*' };
            byte correctAns = 0;
            Console.WriteLine("Простой математический тест\nОтветьте на 3 простых математических вопроса");
            while (taskNum != 4)
            {
                byte whileBreaker3 = 1;
                Random random = new Random();
                int pervoe = random.Next(1, 11);
                int vtoroe = random.Next(1, 11);
                char Operation = operators[random.Next(0, 3)];
                int itog = 0;
                Console.WriteLine($"Пример #{taskNum}: {pervoe} {Operation} {vtoroe}");
                if (Operation == '+') { itog = pervoe + vtoroe; }
                else if (Operation == '-') { itog = pervoe - vtoroe; }
                else if (Operation == '*') { itog = pervoe * vtoroe; }

                Console.WriteLine("Ваш ответ: ");
                string vvod = Console.ReadLine();
                while (whileBreaker3 != 0)
                {
                    if (!int.TryParse(vvod, out int userAnswer))
                    {
                        Console.WriteLine("Это не число, введите число");
                        Console.Write("Введите ответ: ");
                        whileBreaker3 = 0;

                    }
                    else
                    {
                        if (itog == userAnswer)
                        {
                            taskNum++;
                            correctAns++;
                            whileBreaker3 = 0;
                        }
                        else
                        {
                            taskNum++;
                            whileBreaker3 = 0;
                        }
                    }
                }
            }
            Console.WriteLine($"Верных ответов: {correctAns} из 3");
        }

        public static void ArraySorting()
        {
            int[] array;
            int[] CopyArray;

            array = ArrayRandom(VvodRazmeraMassiva(), n);
            CopyArray = NewArray(array);

            VivodArray(array, "Исходный массив до сортировки:");

            int[] arrayForBubble = NewArray(array);
            int[] arrayForSelection = NewArray(array);
            Stopwatch sw = new Stopwatch();

            sw.Start();
            int[] sortedBubble = BubbleSort(arrayForBubble);
            sw.Stop();
            double bubbleTime = sw.Elapsed.TotalMilliseconds;

            sw.Restart();
            int[] sortedSelectoin = SelectionSort(arrayForSelection);
            sw.Stop();
            double selectoinTime = sw.Elapsed.TotalMilliseconds;

            VivodArray(sortedBubble, "Массив после сортировки пузырьком:");
            VivodArray(sortedSelectoin, "Массив после сортировки выбором:");

            Console.WriteLine("=== Сравнение времени выполнения ===");
            Console.WriteLine($"Время сортировки пузырьком: {bubbleTime:F3} мс");
            Console.WriteLine($"Время сортировки выбором: {selectoinTime:F3} мс\n");

            Console.WriteLine("Нажмите любую клавишу, чтобы вернуться в меню...");
            Console.ReadKey();
        }

        public static void Main()
        {
            try
            {
                byte choice;
                bool inMenu = true;
                while (inMenu)
                {
                    Console.WriteLine("========== МЕНЮ ==========\nВыберите действие: \n1. Отгадай ответ\n2. Об авторе\n3. Сортировка массива\n4. Выход\n5. Сыграй в легкую игру ");

                    while (!byte.TryParse(Console.ReadLine(), out choice)) Console.WriteLine("Ошибка! Нужно ввести ЧИСЛО ОТ 1 до 5");

                    switch (choice)
                    {
                        case 1:
                            OtgadayOtvet();
                            break;

                        case 2:
                            ObAvtore();
                            break;
                        case 3:
                            ArraySorting();
                            break;
                        case 4:
                            inMenu = !Vihod();
                            break;
                        case 5:
                            Game();
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ошибка вычисления: " + ex.Message);
            }
        }
    }
}