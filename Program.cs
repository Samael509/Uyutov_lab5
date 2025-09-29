using System;
using System.Text;
using System.Linq;

class Program {
    static void Main() {
        // тест
        GreetUser("Alex");
        Console.WriteLine($"сумма: {AddNumbers(3, 5)}");
        Console.WriteLine($"чётное: {IsEven(4)}");
        Console.WriteLine($"Максимум {FindMax(new int[] { 1, 2, 3, 4, 5, 6 })}");
        Console.WriteLine($"перевод в фаренгейты: {ConvertCelsiusToFahrenheit(25)}");
        Console.WriteLine($"гласных: {CountVowels("пример")}");
        Console.WriteLine($"пароль: {GeneratePassword(13)}");
        Console.WriteLine($"палиндром: {IsPalindrome("level")}");
        int[] array = { 1, 2, 3, 4, 5 };
        int[] reversed = ReverseArray(array);
        Console.WriteLine($"обратный массив: {string.Join(", ", reversed)}");
        CalculatorMenu();

        Console.WriteLine("простые числа (20):");
        PrintPrimeUpTo(20);
    }
    // задание 2
    static void GreetUser(string name) {
        Console.WriteLine($"Привет, {name}! Добро пожаловать в программу");
    }

    // задание 3
    static int AddNumbers(int a, int b) {
        return a + b;
    }

    // задание 4
    static bool IsEven(int num) {
        return num % 2 == 0;
    }

    // задание 5
    static int FindMax(int[] nums) {
        if (nums == null || nums.Length == 0)
            Console.WriteLine("error");
        int max = nums[0];
        foreach (var n in nums) {
            if (n > max)
                max = n;
        }
        return max;
    }

    // задание 6
    static double ConvertCelsiusToFahrenheit(double c) {
        return c * 9 / 5 + 32;
    }

    // задание 7
    static int CountVowels(string input) {
        string vowels = "aeiouyаеиоуюэя".ToLower();
        int k = 0;
        foreach (char c in input) {
            if (vowels.Contains(c))
                k++;
        }
        return k;
    }

    // задание 8
    static string GeneratePassword(int l) {
        const string c = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*";
        Random rand = new Random();
        StringBuilder password = new StringBuilder();

        for (int i = 0; i < l; i++) {
            password.Append(c[rand.Next(c.Length)]);
        }
        return password.ToString();
    }

    // задание 9
    static bool IsPalindrome(string str) {
        string clear = "";
        foreach (char c in str) {
            if (char.IsLetterOrDigit(c)) {
                clear += c;
            }
        }
        clear = clear.ToLower();
        char[] arr = clear.ToCharArray();
        Array.Reverse(arr);
        string reversed = new string(arr);
        return clear == reversed;
    }

    // задание 10
    static int[] ReverseArray(int[] array) {
        int[] newArray = (int[])array.Clone();
        Array.Reverse(newArray);
        return newArray;
    }

    // задание 11
    static void CalculatorMenu() {
        Console.WriteLine("калькулятор:");
        Console.WriteLine("1. сложение");
        Console.WriteLine("2. вычитание");
        Console.WriteLine("3. уножение");
        Console.WriteLine("4. деление");
        Console.Write("выберите операцию");
        int choice = int.Parse(Console.ReadLine());

        Console.Write("введите число: ");
        double n1 = double.Parse(Console.ReadLine());
        Console.Write("введите второе число: ");
        double n2 = double.Parse(Console.ReadLine());

        switch (choice) {
            case 1:
                Console.WriteLine(Add(n1, n2));
                break;
            case 2:
                Console.WriteLine(Subtract(n1, n2));
                break;
            case 3:
                Console.WriteLine(Multiply(n1, n2));
                break;
            case 4:
                Console.WriteLine(Divide(n1, n2));
                break;
            default:
                Console.WriteLine("error");
                break;
        }
    }

    static double Add(double a, double b) {
        return a + b;
    }

    static double Subtract(double a, double b) {
        return a - b;
    }

    static double Multiply(double a, double b) {
        return a * b;
    }

    static double Divide(double a, double b) {
        if (b == 0) {
            Console.WriteLine("error");
        }
        return a / b;
    }

    // задание 12
    static bool IsPrime(int n) {
        if (n <= 1)
            return false;
        if (n == 2)
            return true;
        if (n % 2 == 0)
            return false;
        int kvadrat = (int)Math.Sqrt(n);
        for (int i = 3; i <= kvadrat; i += 2) {
            if (n % i == 0)
                return false;
        }
        return true;
    }

    static void PrintPrimeUpTo(int n) {
        for (int i = 2; i <= n; i++) {
            if (IsPrime(i))
                Console.WriteLine(i);
        }
    }
}

