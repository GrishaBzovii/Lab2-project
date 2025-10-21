using System;
namespace Lab2_Variant12;
using System.Text;

public class Program
{
    // Константи для Завдання 2
    const double A = 0.5;
    const double B = 5.0;
    const double DX = 0.5;

    static void Main(string[] args) // Головний метод
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        bool running = true; // Прапорець для головного циклу

        while (running)
        {
            Console.Clear();
            Console.WriteLine("    Лабораторна робота №2 (Варіант 12)");
            Console.WriteLine("1. Завдання 1: Визначення кольору (switch...case)");
            Console.WriteLine("2. Завдання 2: Обчислення функції (while/do...while)");
            Console.WriteLine("3. Завдання 3: Обробка одновимірного масиву");
            Console.WriteLine("5. Завдання 5: Обробка матриці (двовимірний масив)");
            Console.WriteLine("0. Вихід з програми");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ExecuteTask1();
                    break;
                case "2":
                    ExecuteTask2();
                    break;
                case "3":
                    ExecuteTask3();
                    break;
                case "5":
                    ExecuteTask5();
                    break;
                case "0":
                    Console.WriteLine("\nЗавершення роботи програми. До побачення!");
                    running = false;
                    break;
                default:
                    Console.WriteLine("\nНевірний вибір. Спробуйте ще раз.");
                    break;
            }

            if (running)
            {
                Console.WriteLine("\nНатисніть Enter, щоб повернутися до головного меню...");
                Console.ReadLine();
            }
        }
    }

    // ---------------------- Завдання 1 ----------------------
    static void ExecuteTask1()
    {
        Console.WriteLine("\n Завдання 1: switch...case ");

        int colorNumber = 0; // Змінна для зберігання номера кольору
        bool isValidInput; // Прапорець для перевірки коректності вводу

        do
        {
            Console.Write("Введіть порядковий номер кольору у спектрі (1-7): ");
            string input = Console.ReadLine();

            isValidInput = int.TryParse(input, out colorNumber); // Перевірка чи введено ціле число

            if (isValidInput)
            {
                if (colorNumber < 1 || colorNumber > 7) // Перевірка діапазону
                {
                    Console.WriteLine("Помилка: Номер кольору має бути від 1 до 7.");
                    isValidInput = false;
                }
            }
            else
            {
                Console.WriteLine("Помилка: Введіть ціле число.");
            }

        } while (!isValidInput);

        Console.Write("Ваш колір: ");
        switch (colorNumber)
        {
            case 1: Console.WriteLine("Червоний"); break;
            case 2: Console.WriteLine("Помаранчевий"); break;
            case 3: Console.WriteLine("Жовтий"); break;
            case 4: Console.WriteLine("Зелений"); break;
            case 5: Console.WriteLine("Блакитний"); break;
            case 6: Console.WriteLine("Синій"); break;
            case 7: Console.WriteLine("Фіолетовий"); break;
        }
    }

    // ---------------------- Завдання 2 ----------------------
    static void ExecuteTask2() // Завдання 2
    {
        Console.WriteLine("\n Завдання 2: Обчислення функції while/do while ");
        Console.WriteLine($"Функція: y = (cos(x^2 - 1) + 2) / (log10(x) - sqrt(|x - 1|))");
        Console.WriteLine($"Інтервал: від {A} до {B} з кроком {DX}");

        Console.WriteLine("\n--- Таблиця (WHILE) ---");
        CalculateFunctionWhile(A, B, DX);

        Console.WriteLine("\n--- Таблиця (DO...WHILE) ---");
        CalculateFunctionDoWhile(A, B, DX);
    }
    // Метод для обчислення функції з використанням циклу while для завдання 2
    static void CalculateFunctionWhile(double a, double b, double dx) // Використання циклу while 
    {
        PrintTableHeading(); 
        double x = a; // Початкове значення x
        while (x <= b) // Цикл поки x не перевищить b
        {
            ProcessIteration(x);
            x += dx; // Збільшення x на крок dx
        }
        PrintTableFooter(); 
    }
    // Метод для обчислення функції з використанням циклу do...while для завдання 2
    static void CalculateFunctionDoWhile(double a, double b, double dx) // Використання циклу do...while
    {
        PrintTableHeading();
        double x = a; // Початкове значення x
        if (x > b) // Якщо початкове значення вже більше b
        {
            ProcessIteration(x); // Виконуємо хоча б одну ітерацію
        }
        else
        {
            do
            {
                ProcessIteration(x);
                x += dx; // Збільшення x на крок dx
            } while (x <= b); // Цикл поки x не перевищить b
        }
        PrintTableFooter();
    }
    // Метод для обробки однієї ітерації обчислення функції
    static void ProcessIteration(double x) // Обробка однієї ітерації
    {
        double y; // Результат функції
        string comment = ""; // Примітка щодо результату

        if (x <= 0) // Перевірка на допустимість логарифму
        {
            y = double.NaN; 
            comment = "x <= 0 (Log)"; 
        }
        else
        {
            double num = Math.Cos(Math.Pow(x, 2) - 1.0) + 2.0; // Чисельник
            double den = Math.Log10(x) - Math.Sqrt(Math.Abs(x - 1.0)); // Знаменник

            if (den == 0.0) // Перевірка на ділення на нуль
            {
                y = double.NaN;
                comment = "Ділення на 0";
            }
            else
            {
                y = num / den;
                if (double.IsInfinity(y) || double.IsNaN(y)) comment = "Невизначено"; // Перевірка на нескінченність або невизначеність
                else comment = "OK";
            }
        }

        string y_str = double.IsNaN(y) ? "-" : y.ToString("F4"); // Форматування виводу y
        Console.WriteLine($"|{x,8:F4} |{y_str,14} |{comment,-15}|"); // Вивід рядка таблиці
    }

    static void PrintTableHeading()
    {
        Console.WriteLine("------------------------------------------");
        Console.WriteLine("|    x    |    y = f(x)    |   Примітка    |");
        Console.WriteLine("------------------------------------------");
    }

    static void PrintTableFooter()
    {
        Console.WriteLine("------------------------------------------");
    }

    // ---------------------- Завдання 3 ----------------------
    static void ExecuteTask3()
    {
        Console.WriteLine("\n Завдання 3: Масив ");

        string fillChoice; // Варіант заповнення масиву
        bool isValidChoice; // Прапорець для перевірки коректності вибору

        do
        {
            Console.WriteLine("\nОберіть спосіб заповнення масиву:");
            Console.WriteLine("А) Введення з клавіатури");
            Console.WriteLine("Б) Випадкові числа [-100;100]");
            Console.Write("Ваш вибір (А/Б): ");
            fillChoice = Console.ReadLine().ToUpper(); // Переведення в верхній регістр

            isValidChoice = (fillChoice == "А" || fillChoice == "Б");
            if (!isValidChoice) Console.WriteLine("Помилка вибору!");
        } while (!isValidChoice);

        int n = GetArraySize(); // Отримання розміру масиву
        if (n == 0) return; // Вихід, якщо розмір некоректний

        int[] arr = new int[n]; // Ініціалізація масиву

        if (fillChoice == "А") FillArrayFromKeyboard(arr, n); // Заповнення з клавіатури 
        else FillArrayWithRandom(arr, n);

        Console.WriteLine("\nМасив:"); 
        PrintArray(arr);
        ProcessArray(arr, n);
    }
    // Метод для отримання розміру масиву для завдання 3
    static int GetArraySize() // Отримання розміру масиву
    {
        int n; // Розмір масиву
        bool isValidN; // Прапорець для перевірки коректності вводу
        do
        {
            Console.Write("Введіть розмір масиву N (>0): ");
            string input = Console.ReadLine();

            isValidN = int.TryParse(input, out n) && n > 0;
            if (!isValidN) Console.WriteLine("Помилка!");
        } while (!isValidN);

        return n;
    }
    // Метод для заповнення масиву з клавіатури варінта А
    static void FillArrayFromKeyboard(int[] arr, int n) // Заповнення масиву з клавіатури
    {
        Console.WriteLine($"Введіть {n} чисел:");
        for (int i = 0; i < n; i++) // Цикл для введення кожного елемента
        {
            bool valid; 
            do
            {
                Console.Write($"[{i}]: "); 
                valid = int.TryParse(Console.ReadLine(), out arr[i]); // Спроба конвертації введеного рядка в ціле число
                if (!valid) Console.WriteLine("Помилка!");
            } while (!valid);
        }
    }
    // Метод для заповнення масиву випадковими числами варінта Б
    static void FillArrayWithRandom(int[] arr, int n) // Заповнення масиву випадковими числами
    {
        Random rand = new Random(); // Ініціалізація генератора випадкових чисел
        for (int i = 0; i < n; i++) arr[i] = rand.Next(-100, 101); // Заповнення елементу випадковим числом від -100 до 100
        Console.WriteLine("Готово (рандом).");
    }
    // Метод для обробки масиву (завдання 3) 
    static void ProcessArray(int[] arr, int n) // Обробка масиву
    {
        long productNegative = 1; // Добуток від'ємних елементів
        bool hasNegative = false; // Прапорець наявності від'ємних елементів
        int minElement = arr[0]; // Мінімальний елемент
        int minIndex = 0; // Індекс мінімального елемента

        for (int i = 0; i < n; i++) // Прохід по всіх елементах масиву
        {
            if (arr[i] < 0) { productNegative *= arr[i]; hasNegative = true; } // Якщо елемент від'ємний
            if (arr[i] < minElement) { minElement = arr[i]; minIndex = i; } // Якщо елемент менший за поточний мінімум
        }

        long sumAfterMin = 0; // Сума елементів після мінімального
        for (int i = minIndex + 1; i < n; i++) sumAfterMin += arr[i]; // Обчислення суми після мінімального
        if (!hasNegative) productNegative = 0; // Якщо від'ємних елементів не було, добуток дорівнює 0

        Console.WriteLine("\n--- Результат ---");
        Console.WriteLine($"Добуток від'ємних: {productNegative}");
        Console.WriteLine($"Мінімум: {minElement} (індекс {minIndex})");
        Console.WriteLine($"Сума після нього: {sumAfterMin}");
    }

    static void PrintArray(int[] arr) // Вивід масиву
    {
        Console.WriteLine("[ " + string.Join(", ", arr) + " ]"); // Вивід елементів масиву через кому
    }
    // метод для тестування варінта А 3 завдання
    public static (long productNegative, int minElement, int minIndex, long sumAfterMin) ProcessArrayVariantA(int[] arr)
    {
        int n = arr.Length; // Розмір масиву
        long productNegative = 1; // Добуток від'ємних елементів
        bool hasNegative = false; // Прапорець наявності від'ємних елементів
        int minElement = arr[0]; // Мінімальний елемент
        int minIndex = 0; // Індекс мінімального елемента

        for (int i = 0; i < n; i++) // Прохід по всіх елементах масиву
        {
            if (arr[i] < 0) // Якщо елемент від'ємний
            {
                productNegative *= arr[i]; // Множимо на добуток
                hasNegative = true; // Встановлюємо прапорець
            }
            if (arr[i] < minElement) // Якщо елемент менший за поточний мінімум
            {
                minElement = arr[i]; // Оновлюємо мінімальний елемент
                minIndex = i; // Оновлюємо індекс мінімального елемента
            }
        }

        long sumAfterMin = 0; // Сума елементів після мінімального
        for (int i = minIndex + 1; i < n; i++) sumAfterMin += arr[i]; // Обчислення суми після мінімального
        if (!hasNegative) productNegative = 0; // Якщо від'ємних елементів не було, добуток дорівнює 0

        return (productNegative, minElement, minIndex, sumAfterMin); // Повертаємо результати
    }

    // ---------------------- ЗАВДАННЯ 5 (матриця) ----------------------
    static void ExecuteTask5()
    {
        Console.WriteLine("\n Завдання 5: Матриця (сумма від'ємних елементів) ");

        string fillChoice; // Варіант заповнення матриці
        bool isValidChoice; // Прапорець для перевірки коректності вибору

        do
        {
            Console.WriteLine("\nОберіть спосіб заповнення матриці:");
            Console.WriteLine("А) Введення з клавіатури");
            Console.WriteLine("Б) Випадкові числа [-100;100]");
            Console.Write("Ваш вибір (А/Б): ");
            fillChoice = Console.ReadLine().ToUpper();

            isValidChoice = (fillChoice == "А" || fillChoice == "Б"); // Перевірка коректності вибору
            if (!isValidChoice) Console.WriteLine("Помилка вибору!");
        } while (!isValidChoice);

        int rows = GetDimension("рядків (n)"); // Отримання кількості рядків
        int cols = GetDimension("стовпців (m)"); // Отримання кількості стовпців

        int[,] matrix = new int[rows, cols]; // Ініціалізація матриці

        if (fillChoice == "А") FillMatrixManual(matrix, rows, cols); // Заповнення з клавіатури
        else FillMatrixRandom(matrix, rows, cols); // Заповнення випадковими числами

        Console.WriteLine("\nМатриця:");
        PrintMatrix(matrix, rows, cols); // Вивід матриці

        long sumNegatives = CalculateNegativeSum(matrix, rows, cols); // Обчислення суми від'ємних елементів
        Console.WriteLine($"\n Сума всіх від'ємних елементів: {sumNegatives}"); // Вивід результату
    }
    // Метод для отримання розміру виміру матриці
    static int GetDimension(string name) // Отримання розміру виміру матриці
    {
        int value; // Розмір виміру
        bool valid; // Прапорець для перевірки коректності вводу
        do
        {
            Console.Write($"Введіть кількість {name}: "); 
            valid = int.TryParse(Console.ReadLine(), out value) && value > 0; // Перевірка чи введено ціле число більше 0
            if (!valid) Console.WriteLine("Помилка напишіть ціле число!");
        } while (!valid);
        return value;
    }
    // Метод для заповнення матриці з клавіатури варінта А
    static void FillMatrixManual(int[,] matrix, int rows, int cols) // Заповнення матриці з клавіатури
    {
        Console.WriteLine("Введіть елементи матриці:");
        for (int i = 0; i < rows; i++) // Прохід по рядках
        {
            for (int j = 0; j < cols; j++) // Прохід по стовпцях
            {
                bool valid; //  
                do
                {
                    Console.Write($"[{i},{j}]: ");
                    valid = int.TryParse(Console.ReadLine(), out matrix[i, j]); // Спроба конвертації введеного рядка в ціле число
                    if (!valid) Console.WriteLine("Помилка напишіть ціле число!");
                } while (!valid);
            }
        }
    }
    // Метод для заповнення матриці випадковими числами варінта Б
    static void FillMatrixRandom(int[,] matrix, int rows, int cols) // Заповнення матриці випадковими числами
    {
        Random rand = new Random(); // Генератор випадкових числел
        for (int i = 0; i < rows; i++) // Прохід по рядках
            for (int j = 0; j < cols; j++) // Прохід по стовпцях
                matrix[i, j] = rand.Next(-100, 101); // Заповнення елементу випадковим числом від -100 до 100

        Console.WriteLine(" Матриця заповнена випадковими числами.");
    }
    // Метод для виводу матриці
    static void PrintMatrix(int[,] matrix, int rows, int cols) // Вивід матриці
    {
        for (int i = 0; i < rows; i++) // Прохід по рядках
        {
            Console.Write("[ "); 
            for (int j = 0; j < cols; j++) // Прохід по стовпцях
            {
                Console.Write(matrix[i, j] + " "); // Вивід елемента
            }
            Console.WriteLine("]");
        }
    }
    // Метод для обчислення суми від'ємних елементів матриці
    static long CalculateNegativeSum(int[,] matrix, int rows, int cols) // Обчислення суми від'ємних елементів матриці
    {
        long sum = 0; // Змінна для зберігання суми
        for (int i = 0; i < rows; i++) // Прохід по рядках
            for (int j = 0; j < cols; j++) // Прохід по стовпцях
                if (matrix[i, j] < 0) sum += matrix[i, j]; // Якщо елемент від'ємний, додаємо його до суми

        return sum; // Повертаємо суму
    }
}
