using HW_T06_16_06_2026;
using System;

class Program
{
    static void Main(string[] args)
    {

        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== 4 Завдання ===");

        Shape[] shapes = new Shape[]
        {
            new Rectangle(5, 2),
            new Circle(1),
            new RightTriangle(6, 7),
            new Trapezoid(1, 6, 3)
        };

        foreach (var shape in shapes)
        {
            Console.WriteLine($"Площа фігури {shape.GetType().Name}: {shape.CalculateArea():F2}");
        }

        Console.WriteLine("\n-----------------------------------\n");


        Console.WriteLine("=== 5 Завдання ===\n");

        try
        {
            Console.WriteLine("Створюємо людину з віком 25");
            Person p1 = new Person(25);
            Console.WriteLine($"Успішно! Вік людини: {p1.Age}\n");
        }
        catch (InvalidAgeException ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}\n");
        }

        try
        {
            Console.WriteLine("Створюємо людину з віком -5");
            Person p2 = new Person(-5);
            Console.WriteLine($"Успішно! Вік людини: {p2.Age}\n");
        }
        catch (InvalidAgeException ex)
        {
            Console.WriteLine($"Перехоплено виключення: {ex.Message}\n");
        }

        try
        {
            Console.WriteLine("Створюємо людину з віком 150.");
            Person p3 = new Person(150);
            Console.WriteLine($"Успішно! Вік людини: {p3.Age}\n");
        }
        catch (InvalidAgeException ex)
        {
            Console.WriteLine($"Перехоплено виключення: {ex.Message}\n");
        }
    }
}