using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            if (int.TryParse(Console.ReadLine(), out int result))
            {
                return result;
            }

            Console.WriteLine("Ошибка: введите целое число.");
        }
    }

    public static string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    public static bool Confirm(string prompt = "Вы уверены? (y/n): ")
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim().ToLower();
            if (input == "y" || input == "yes" || input == "да" || input == "д") return true;
            if (input == "n" || input == "no" || input == "нет" || input == "н") return false;
            Console.WriteLine("Пожалуйста, введите y/n (да/нет).");
        }
    }
}
