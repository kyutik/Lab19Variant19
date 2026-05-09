using System;
using System.Text;

internal class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("Лабораторна робота №19");
        Console.WriteLine("Варіант 19");
        Console.WriteLine();

        string text = ReadLineNotNull("Введіть рядок: ");

        Console.WriteLine();
        Console.WriteLine("а) Видалення підрядка заданої довжини");
        int position = ReadInt("Введіть позицію початку видалення (нумерація з 1): ");
        int length = ReadInt("Введіть довжину підрядка для видалення: ");

        if (TryDeleteSubstring(text, position, length, out string changedText))
        {
            Console.WriteLine("Рядок після видалення:");
            Console.WriteLine(changedText);
        }
        else
        {
            Console.WriteLine("Помилка: некоректна позиція або довжина видалення.");
        }

        Console.WriteLine();
        Console.WriteLine("б) Пошук першого та останнього входження підрядка");
        string pattern = ReadLineNotNull("Введіть підрядок для пошуку: ");

        if (pattern.Length == 0)
        {
            Console.WriteLine("Помилка: підрядок для пошуку не може бути порожнім.");
            return;
        }

        int firstPosition = FindFirstOccurrence(text, pattern);
        int lastPosition = FindLastOccurrence(text, pattern);

        if (firstPosition == 0)
        {
            Console.WriteLine("Підрядок не знайдено.");
        }
        else
        {
            Console.WriteLine($"Позиція першого входження: {firstPosition}");
            Console.WriteLine($"Позиція останнього входження: {lastPosition}");
        }
    }

    private static bool TryDeleteSubstring(string text, int position, int count, out string result)
    {
        result = text;

        if (text.Length == 0)
        {
            return position == 1 && count == 0;
        }

        if (position < 1 || position > text.Length)
        {
            return false;
        }

        if (count < 0)
        {
            return false;
        }

        int startIndex = position - 1;
        int endIndex = startIndex + count;

        if (endIndex > text.Length)
        {
            return false;
        }

        char[] newChars = new char[text.Length - count];
        int newIndex = 0;

        for (int i = 0; i < text.Length; i++)
        {
            if (i < startIndex || i >= endIndex)
            {
                newChars[newIndex] = text[i];
                newIndex++;
            }
        }

        result = new string(newChars);
        return true;
    }

    private static int FindFirstOccurrence(string text, string pattern)
    {
        if (pattern.Length == 0 || pattern.Length > text.Length)
        {
            return 0;
        }

        for (int i = 0; i <= text.Length - pattern.Length; i++)
        {
            if (IsSubstringAt(text, pattern, i))
            {
                return i + 1;
            }
        }

        return 0;
    }

    private static int FindLastOccurrence(string text, string pattern)
    {
        if (pattern.Length == 0 || pattern.Length > text.Length)
        {
            return 0;
        }

        for (int i = text.Length - pattern.Length; i >= 0; i--)
        {
            if (IsSubstringAt(text, pattern, i))
            {
                return i + 1;
            }
        }

        return 0;
    }

    private static bool IsSubstringAt(string text, string pattern, int startIndex)
    {
        for (int i = 0; i < pattern.Length; i++)
        {
            if (text[startIndex + i] != pattern[i])
            {
                return false;
            }
        }

        return true;
    }

    private static string ReadLineNotNull(string message)
    {
        Console.Write(message);
        string? input = Console.ReadLine();

        return input ?? "";
    }

    private static int ReadInt(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int number))
            {
                return number;
            }

            Console.WriteLine("Помилка: введіть ціле число.");
        }
    }
}