using System;

delegate double AreaDelegate();

abstract class Figure
{
    public abstract double GetArea();
}

class Circle : Figure
{
    public double Radius { get; set; }
    public Circle(double radius) => Radius = radius;
    public override double GetArea() => Math.PI * Radius * Radius;
}

class Rectangle : Figure
{
    public double Width { get; set; }
    public double Height { get; set; }
    public Rectangle(double width, double height) { Width = width; Height = height; }
    public override double GetArea() => Width * Height;
}

class Triangle : Figure
{
    public double Base { get; set; }
    public double Height { get; set; }
    public Triangle(double b, double h) { Base = b; Height = h; }
    public override double GetArea() => 0.5 * Base * Height;
}

class Program1
{
    static void Main()
    {
        Console.WriteLine("Выберите фигуру (1 - Круг, 2 - Прямоугольник, 3 - Треугольник):");
        string choice = Console.ReadLine();
        Figure fig = null;

        switch (choice)
        {
            case "1":
                Console.Write("Введите радиус: ");
                double r = double.Parse(Console.ReadLine());
                fig = new Circle(r);
                break;
            case "2":
                Console.Write("Введите ширину: ");
                double w = double.Parse(Console.ReadLine());
                Console.Write("Введите высоту: ");
                double h = double.Parse(Console.ReadLine());
                fig = new Rectangle(w, h);
                break;
            case "3":
                Console.Write("Введите основание: ");
                double b = double.Parse(Console.ReadLine());
                Console.Write("Введите высоту: ");
                double th = double.Parse(Console.ReadLine());
                fig = new Triangle(b, th);
                break;
        }

        if (fig != null)
        {
            AreaDelegate del = fig.GetArea;
            Console.WriteLine($"Площадь фигуры: {del()}");
        }
    }
}
