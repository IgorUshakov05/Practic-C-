    {
        Console.WriteLine("Задача 1: Объем параллелепипеда");
        Task1_VolumeOfParallelepiped();
        Console.WriteLine(new string('-', 40));

        Console.WriteLine("Задача 2: Среднемесячная зарплата");
        Task2_AverageSalary();
        Console.WriteLine(new string('-', 40));

        Console.WriteLine("Задача 3: Стоимость блюда \"Шадринский гусь\"");
        Task3_CostOfDish();
        Console.WriteLine(new string('-', 40));

        Console.WriteLine("Задача 4: Время догоняния полицейских");
        Task4_CatchingTime();
        Console.WriteLine(new string('-', 40));

        Console.WriteLine("Задача 5: Вычисление a^b");
        Task5_PowerCalculation();
    }

    // Задача 1
    static void Task1_VolumeOfParallelepiped()
    {
        Console.Write("Введите длину стороны a основания: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Введите длину стороны b основания: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Введите угол между сторонами в градусах: ");
        double angleDegrees = double.Parse(Console.ReadLine());

        Console.Write("Введите высоту параллелепипеда h: ");
        double h = double.Parse(Console.ReadLine());

        double angleRadians = angleDegrees * Math.PI / 180.0;
        double volume = a * b * Math.Sin(angleRadians) * h;

        Console.WriteLine($"Объем параллелепипеда: {volume:F3}");
    }

    // Задача 2
    static void Task2_AverageSalary()
    {
        Console.Write("Введите ежедневную прибыль (Р): ");
        double P = double.Parse(Console.ReadLine());

        double profitAfterTax = P * 0.3;        // после 70% налога
        double profitForSalaryPerDay = profitAfterTax * 0.7; // 70% от оставшегося для зарплаты

        int employees = 8;
        int workingDaysPerMonth = 22;

        double monthlySalaryPerEmployee = (profitForSalaryPerDay * workingDaysPerMonth) / employees;

        Console.WriteLine($"Среднемесячная зарплата одного работника: {monthlySalaryPerEmployee:F2}");
    }

    // Задача 3
    static void Task3_CostOfDish()
    {
        Console.Write("Введите вес гуся (кг): ");
        double gooseKg = double.Parse(Console.ReadLine());

        Console.Write("Введите цену за кг гуся: ");
        double goosePrice = double.Parse(Console.ReadLine());

        double riceGrams = 300;
        Console.Write("Введите цену за кг риса: ");
        double ricePrice = double.Parse(Console.ReadLine());

        double appleGrams = 700;
        Console.Write("Введите цену за кг яблок: ");
        double applePrice = double.Parse(Console.ReadLine());

        double gooseCost = gooseKg * goosePrice;
        double riceCost = (riceGrams / 1000.0) * ricePrice;
        double appleCost = (appleGrams / 1000.0) * applePrice;

        double totalCost = gooseCost + riceCost + appleCost;

        Console.WriteLine($"Стоимость блюда \"Шадринский гусь\": {totalCost:F2}");
    }

    // Задача 4
    static void Task4_CatchingTime()
    {
        double distance = 240; // м
        double speedPolice = 40; // м/с
        double speedCriminal = 38; // м/с

        if (speedPolice <= speedCriminal)
        {
            Console.WriteLine("Полицейские не догонят преступника.");
        }
        else
        {
            double timeSeconds = distance / (speedPolice - speedCriminal);
            Console.WriteLine($"Полицейские догонят преступника через {timeSeconds:F2} секунд.");
        }
    }

    // Задача 5
    static void Task5_PowerCalculation()
    {
        Console.Write("Введите число a (вещественное): ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Введите число b (целое неотрицательное): ");
        int b;
        bool isParsed = int.TryParse(Console.ReadLine(), out b);

        if (!isParsed || b < 0)
        {
            Console.WriteLine("Ошибка: степень b должна быть целым неотрицательным числом.");
            return;
        }

        double result = Math.Pow(a, b);

        Console.WriteLine($"{a} в степени {b} равно {result}");
    }
