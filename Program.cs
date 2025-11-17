using System;
using System.Globalization;

class Program
{
    // Константы тарифов
    const double TARIFF_WATER = 50.22;
    const double TARIFF_GAS = 10.75;
    const double TARIFF_ENERGY = 6.16;

    const int MAX_VALUE_CUBE = 1000;
    const int MAX_VALUE_KVT = 5000;
    const int MIN_VALUE = 0;
    const int ROUND_VALUE = 2;

    // Перечисление для льгот
    enum BenefitType
    {
        None = 0,
        Pensioner = 1,
        LargeFamily = 2,
        Disabled = 3
    }

    // Перечисление для штрафов
    enum PenaltyType
    {
        None = 0,
        OneMonth = 1,
        ThreeMonths = 2
    }

    static void Main(string[] args)
    {
        try
        {
            RunProgram();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла непредвиденная ошибка: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Спасибо за использование калькулятора!");
            Console.WriteLine("Не забывайте оплачивать коммуналку вовремя!");
            Console.ReadKey();
        }
    }

    static void RunProgram()
    {
        bool continueProgram = true;

        while (continueProgram)
        {
            Console.Clear();
            Console.WriteLine("=== КАЛЬКУЛЯТОР ЖКХ ===");
            Console.WriteLine("1. Рассчитать платеж");
            Console.WriteLine("2. Выйти");
            Console.Write("Выберите действие: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CalculatePayment();
                    break;
                case "2":
                    continueProgram = false;
                    break;
                default:
                    Console.WriteLine("Неверный выбор! Нажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    static void CalculatePayment()
    {
        try
        {
            bool newCalculation = true;

            while (newCalculation)
            {
                Console.Clear();
                Console.WriteLine("=== РАСЧЕТ ПЛАТЕЖА ===");

                // Ввод расходов с валидацией
                double waterUsage = GetValidatedInput("воды", "м³", MIN_VALUE, MAX_VALUE_CUBE);
                double gasUsage = GetValidatedInput("газа", "м³", MIN_VALUE, MAX_VALUE_CUBE);
                double energyUsage = GetValidatedInput("электроэнергии", "кВт·ч", MIN_VALUE, MAX_VALUE_KVT);

                // Выбор льгот
                BenefitType benefit = GetBenefitType();

                // Выбор штрафов
                PenaltyType penalty = GetPenaltyType();

                // Расчет и вывод результатов
                DisplayCalculation(waterUsage, gasUsage, energyUsage, benefit, penalty);

                // Меню после расчета
                newCalculation = ShowPostCalculationMenu();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка при расчете: {ex.Message}");
            Console.WriteLine("Нажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }

    static double GetValidatedInput(string utilityName, string unit, double min, double max)
    {
        while (true)
        {
            try
            {
                Console.Write($"Введите расход {utilityName} ({unit}): ");
                string input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                    throw new ArgumentException("Введите значение!");

                string normalizedInput = input.Replace('.', ',');

                if (double.TryParse(normalizedInput, out double result))
                {
                    if (result < min)
                        throw new ArgumentException($"Расход {utilityName} не может быть меньше {min}!");

                    if (result > max)
                        throw new ArgumentException($"Расход {utilityName} не может превышать {max}!");

                    return result;
                }
                else
                {
                    throw new ArgumentException("Введите корректное число!");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка: Слишком большое число!");
            }
        }
    }

    static BenefitType GetBenefitType()
    {
        while (true)
        {
            try
            {
                Console.WriteLine("\nВыберите льготы:");
                Console.WriteLine("0 - Нет льгот");
                Console.WriteLine("1 - Пенсионер (скидка 30% на электроэнергию)");
                Console.WriteLine("2 - Многодетная семья (скидка 20% на воду и газ)");
                Console.WriteLine("3 - Инвалид (скидка 50% на все услуги)");
                Console.Write("Ваш выбор: ");

                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice) && Enum.IsDefined(typeof(BenefitType), choice))
                {
                    return (BenefitType)choice;
                }
                else
                {
                    throw new ArgumentException("Неверный выбор льгот!");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    static PenaltyType GetPenaltyType()
    {
        while (true)
        {
            try
            {
                Console.WriteLine("\nЕсть ли просрочка оплаты?");
                Console.WriteLine("0 - Нет просрочки");
                Console.WriteLine("1 - Просрочка до 1 месяца (+5% к сумме)");
                Console.WriteLine("2 - Просрочка более 3 месяцев (+10% к сумме)");
                Console.Write("Ваш выбор: ");

                string input = Console.ReadLine();

                if (int.TryParse(input, out int choice) && Enum.IsDefined(typeof(PenaltyType), choice))
                {
                    return (PenaltyType)choice;
                }
                else
                {
                    throw new ArgumentException("Неверный выбор штрафа!");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    static void DisplayCalculation(double waterUsage, double gasUsage, double energyUsage,
                                 BenefitType benefit, PenaltyType penalty)
    {
        Console.WriteLine("\n=== РЕЗУЛЬТАТ ===");

        // Базовый расчет
        double waterCost = waterUsage * TARIFF_WATER;
        double gasCost = gasUsage * TARIFF_GAS;
        double energyCost = energyUsage * TARIFF_ENERGY;

        // Применение льгот
        double waterDiscount = 0;
        double gasDiscount = 0;
        double energyDiscount = 0;

        switch (benefit)
        {
            case BenefitType.Pensioner:
                energyDiscount = energyCost * 0.3;
                energyCost -= energyDiscount;
                Console.WriteLine("Применена льгота: Пенсионер (30% на электроэнергию)");
                break;
            case BenefitType.LargeFamily:
                waterDiscount = waterCost * 0.2;
                gasDiscount = gasCost * 0.2;
                waterCost -= waterDiscount;
                gasCost -= gasDiscount;
                Console.WriteLine("Применена льгота: Многодетная семья (20% на воду и газ)");
                break;
            case BenefitType.Disabled:
                waterDiscount = waterCost * 0.5;
                gasDiscount = gasCost * 0.5;
                energyDiscount = energyCost * 0.5;
                waterCost -= waterDiscount;
                gasCost -= gasDiscount;
                energyCost -= energyDiscount;
                Console.WriteLine("Применена льгота: Инвалид (50% на все услуги)");
                break;
        }

        // Вывод стоимости услуг
        Console.WriteLine($"Вода: {waterCost:F2} руб." + (waterDiscount > 0 ? $" (скидка {Math.Round(waterDiscount,ROUND_VALUE)} руб.)" : ""));
        Console.WriteLine($"Газ: {gasCost:F2} руб." + (gasDiscount > 0 ? $" (скидка {Math.Round(gasDiscount,ROUND_VALUE)} руб.)" : ""));
        Console.WriteLine($"Электричество: {energyCost:F2} руб." + (energyDiscount > 0 ? $" (скидка {Math.Round(energyDiscount,ROUND_VALUE)} руб.)" : ""));

        double totalCost = waterCost + gasCost + energyCost;

        // Применение штрафов
        double penaltyAmount = 0;
        switch (penalty)
        {
            case PenaltyType.OneMonth:
                penaltyAmount = totalCost * 0.05;
                totalCost += penaltyAmount;
                Console.WriteLine($"Штраф за просрочку (1 месяц): {Math.Round(penaltyAmount, ROUND_VALUE)} руб.");
                break;
            case PenaltyType.ThreeMonths:
                penaltyAmount = totalCost * 0.1;
                totalCost += penaltyAmount;
                Console.WriteLine($"Штраф за просрочку (>3 месяцев): +{Math.Round(penaltyAmount,ROUND_VALUE)} руб.");
                break;
        }

        Console.WriteLine($"ОБЩАЯ СУММА: {Math.Round(totalCost,ROUND_VALUE)} руб.");
    }

    static bool ShowPostCalculationMenu()
    {
        while (true)
        {
            try
            {
                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("1. Новый расчет");
                Console.WriteLine("2. Вернуться в меню");
                Console.Write("Ваш выбор: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        return true;
                    case "2":
                        return false;
                    default:
                        throw new ArgumentException("Неверный выбор!");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}