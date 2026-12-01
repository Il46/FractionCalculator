using System;
using System.Collections.Generic;
using System.Text;

namespace FractionCalculator
{
    class Program
    {
        private static readonly List<string> history = new List<string>();

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool keepRunning = true;

            while (keepRunning)
            {
                Console.Clear();
                Console.WriteLine("================================");
                Console.WriteLine("       КАЛЬКУЛЯТОР ДРОБЕЙ");
                Console.WriteLine("================================");
                Console.WriteLine();

                Console.WriteLine("Выберите операцию:");
                Console.WriteLine("1. Сложение (+)");
                Console.WriteLine("2. Вычитание (-)");
                Console.WriteLine("3. Умножение (*)");
                Console.WriteLine("4. Деление (/)");
                Console.WriteLine("5. Сравнение (==, !=, >, <)");
                Console.WriteLine("6. Сокращение и анализ дроби");
                Console.WriteLine("7. Возведение в степень");
                Console.WriteLine("8. Обратная дробь");
                Console.WriteLine("9. История вычислений");
                Console.WriteLine("0. Выход");
                Console.WriteLine();

                int choice = ReadIntInRange("Ваш выбор: ", 0, 9);
                Console.WriteLine();

                if (choice == 0)
                {
                    break;
                }

                if (choice == 9)
                {
                    ShowHistory();
                }
                else
                {
                    try
                    {
                        ExecuteOperation(choice);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                }

                Console.WriteLine();
                keepRunning = AskToContinue();
            }
        }

        private static void ExecuteOperation(int choice)
        {
            if (choice >= 1 && choice <= 5)
            {
                Console.WriteLine("Введите первую дробь:");
                Fraction f1 = ReadFraction();
                Console.WriteLine();

                Console.WriteLine("Введите вторую дробь:");
                Fraction f2 = ReadFraction();
                Console.WriteLine();

                Console.WriteLine("Результат:");
                string record = "";

                switch (choice)
                {
                    case 1:
                        Fraction sum = f1 + f2;
                        record = $"{f1} + {f2} = {sum} (смешанное: {sum.ToMixedNumber()}, десятичное: {sum.ToDecimal():F4})";
                        break;
                    case 2:
                        Fraction diff = f1 - f2;
                        record = $"{f1} - {f2} = {diff} (смешанное: {diff.ToMixedNumber()}, десятичное: {diff.ToDecimal():F4})";
                        break;
                    case 3:
                        Fraction prod = f1 * f2;
                        record = $"{f1} * {f2} = {prod} (смешанное: {prod.ToMixedNumber()}, десятичное: {prod.ToDecimal():F4})";
                        break;
                    case 4:
                        Fraction quot = f1 / f2;
                        record = $"{f1} / {f2} = {quot} (смешанное: {quot.ToMixedNumber()}, десятичное: {quot.ToDecimal():F4})";
                        break;
                    case 5:
                        string sign = f1 == f2 ? "==" : (f1 > f2 ? ">" : "<");
                        string notEqualNote = f1 != f2 ? " (дроби не равны)" : " (дроби равны)";
                        record = $"{f1} {sign} {f2}{notEqualNote}";
                        break;
                }

                Console.WriteLine(record);
                history.Add(record);
            }
            else if (choice == 6)
            {
                Console.WriteLine("Введите дробь:");
                int num = ReadInt("Числитель: ");
                int den = ReadNonZeroInt("Знаменатель: ");

                Fraction f = new Fraction(num, den);
                string typeText = f.IsProper() ? "правильная" : "неправильная";

                Console.WriteLine();
                Console.WriteLine("Результат:");
                string record = $"Исходная: {num}/{den} -> Сокращенная: {f} | Тип: {typeText} | Смешанное число: {f.ToMixedNumber()} | Десятичная: {f.ToDecimal():F4}";
                Console.WriteLine(record);
                history.Add(record);
            }
            else if (choice == 7)
            {
                Console.WriteLine("Введите дробь:");
                Fraction f = ReadFraction();
                int exp = ReadInt("Введите степень (целое число): ");

                Fraction powered = f.Power(exp);
                Console.WriteLine();
                Console.WriteLine("Результат:");
                string record = $"({f})^{exp} = {powered} (смешанное: {powered.ToMixedNumber()}, десятичное: {powered.ToDecimal():F4})";
                Console.WriteLine(record);
                history.Add(record);
            }
            else if (choice == 8)
            {
                Console.WriteLine("Введите дробь:");
                Fraction f = ReadFraction();

                Fraction inv = f.Reciprocal();
                Console.WriteLine();
                Console.WriteLine("Результат:");
                string record = $"Обратная дробь для {f} -> {inv} (смешанное: {inv.ToMixedNumber()}, десятичное: {inv.ToDecimal():F4})";
                Console.WriteLine(record);
                history.Add(record);
            }
        }

        private static void ShowHistory()
        {
            Console.WriteLine("=== ИСТОРИЯ ВЫЧИСЛЕНИЙ ===");
            if (history.Count == 0)
            {
                Console.WriteLine("История пуста.");
                return;
            }

            for (int i = 0; i < history.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {history[i]}");
            }
        }

        private static Fraction ReadFraction()
        {
            int numerator = ReadInt("Числитель: ");
            int denominator = ReadNonZeroInt("Знаменатель: ");
            return new Fraction(numerator, denominator);
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;

                Console.WriteLine("Ошибка ввода! Введите целое число.");
            }
        }

        private static int ReadNonZeroInt(string prompt)
        {
            while (true)
            {
                int value = ReadInt(prompt);
                if (value != 0)
                    return value;

                Console.WriteLine("Ошибка! Знаменатель не может быть равен нулю.");
            }
        }

        private static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                int value = ReadInt(prompt);
                if (value >= min && value <= max)
                    return value;

                Console.WriteLine($"Ошибка! Введите число от {min} до {max}.");
            }
        }

        private static bool AskToContinue()
        {
            while (true)
            {
                Console.Write("Продолжить работу? (Да / Нет): ");
                string? answer = Console.ReadLine()?.Trim().ToLower();

                if (answer == "да" || answer == "д" || answer == "yes" || answer == "y")
                    return true;

                if (answer == "нет" || answer == "н" || answer == "no" || answer == "n")
                    return false;

                Console.WriteLine("Введите 'Да' или 'Нет'.");
            }
        }
    }
}
