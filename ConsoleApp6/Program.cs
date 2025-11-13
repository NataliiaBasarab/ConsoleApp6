using System;

class Car
{
    // 🔹 Поля класу
    public string Name { get; set; }
    public string Color { get; set; }
    public double Price { get; set; }
    public const string CompanyName = "AutoCorp";

    // 🔹 Конструктор за замовчуванням
    public Car()
    {
        Name = "Unknown";
        Color = "Undefined";
        Price = 0.0;
    }

    // 🔹 Конструктор із параметрами
    public Car(string name, string color, double price)
    {
        Name = name;
        Color = color;
        Price = price;
    }

    // 🔹 Метод введення даних
    public void Input()
    {
        Console.Write("Введіть назву авто: ");
        Name = Console.ReadLine();

        Console.Write("Введіть колір авто: ");
        Color = Console.ReadLine();

        Console.Write("Введіть ціну авто: ");
        Price = double.Parse(Console.ReadLine());
    }

    // 🔹 Метод виведення даних
    public void Print()
    {
        Console.WriteLine($"Назва: {Name}, Колір: {Color}, Ціна: {Price:F2}, Компанія: {CompanyName}");
    }

    // 🔹 Метод зміни ціни на x%
    public void ChangePrice(double x)
    {
        Price -= Price * x / 100.0;
    }

    // 🔹 Метод повертає рядок з інформацією про авто
    public string PrintInfo()
    {
        return $"Назва: {Name}, Колір: {Color}, Ціна: {Price:F2}, Компанія: {CompanyName}";
    }
}

class Program
{
    static void Main()
    {
        // 🔹 Створення масиву з 3 автомобілів
        Car[] cars = new Car[3];

        Console.WriteLine("=== Введення даних про 3 авто ===");
        for (int i = 0; i < cars.Length; i++)
        {
            Console.WriteLine($"\nАвто №{i + 1}:");
            cars[i] = new Car();
            cars[i].Input();
        }

        // 🔹 Зменшення ціни на 10%
        Console.WriteLine("\n=== Зменшення ціни на 10% ===");
        foreach (var car in cars)
        {
            car.ChangePrice(10);
            car.Print();
        }

        // 🔹 Перефарбування білих авто
        Console.WriteLine("\nВведіть новий колір для авто, які зараз 'white': ");
        string newColor = Console.ReadLine();

        foreach (var car in cars)
        {
            if (car.Color.ToLower() == "white")
                car.Color = newColor;
        }

        // 🔹 Виведення оновлених даних через PrintInfo()
        Console.WriteLine("\n=== Оновлені дані про автомобілі ===");
        foreach (var car in cars)
        {
            Console.WriteLine(car.PrintInfo());
        }
    }
}
