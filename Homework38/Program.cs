using System;

interface IOutput
{
    void Show();
    void Show(string info);
}
interface IMath
{
    int Max();
    int Min();
    float Avg();
    bool Search(int valueToSearch);
}

interface ISort
{
    void SortAsc();
    void SortDesc();
    void SortByParam(bool isAsc);
}

class Array : IOutput, IMath, ISort
{
    private int[] arr;

    public Array(int[] arr)
    {
        this.arr = arr;
    }

    public void Show()
    {
        foreach (int i in arr)
            Console.Write(i + " ");
        Console.WriteLine();
    }

    public void Show(string info)
    {
        Console.WriteLine(info);
        Show();
    }

    public int Max()
    {
        int max = arr[0];
        foreach (int i in arr)
            if (i > max) max = i;
        return max;
    }

    public int Min()
    {
        int min = arr[0];
        foreach (int i in arr)
            if (i < min) min = i;
        return min;
    }

    public float Avg()
    {
        int sum = 0;
        foreach (int i in arr)
            sum += i;
        return (float)sum / arr.Length;
    }

    public bool Search(int valueToSearch)
    {
        foreach (int i in arr)
            if (i == valueToSearch) return true;
        return false;
    }

    public void SortAsc()
    {
        System.Array.Sort(arr);
    }

    public void SortDesc()
    {
        System.Array.Sort(arr);
        System.Array.Reverse(arr);
    }

    public void SortByParam(bool isAsc)
    {
        if (isAsc) SortAsc();
        else SortDesc();
    }
}

interface IShape
{
    double CalculateArea();
    double CalculatePerimeter();
}

class Circle : IShape
{
    private double radius;

    public Circle(double radius)
    {
        this.radius = radius;
    }

    public double CalculateArea()
    {
        return Math.PI * radius * radius;
    }

    public double CalculatePerimeter()
    {
        return 2 * Math.PI * radius;
    }
}

class Rectangle : IShape
{
    private double width;
    private double height;

    public Rectangle(double w, double h)
    {
        width = w;
        height = h;
    }

    public double CalculateArea()
    {
        return width * height;
    }

    public double CalculatePerimeter()
    {
        return 2 * (width + height);
    }
}

class Triangle : IShape
{
    private double a, b, c;

    public Triangle(double a, double b, double c)
    {
        this.a = a;
        this.b = b;
        this.c = c;
    }

    public double CalculatePerimeter()
    {
        return a + b + c;
    }

    public double CalculateArea()
    {
        double p = CalculatePerimeter() / 2;
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }
}

interface IDrivable
{
    void StartEngine();
    void StopEngine();
    void Drive();
}

class Car : IDrivable
{
    public void StartEngine()
    {
        Console.WriteLine("Car engine started");
    }

    public void StopEngine()
    {
        Console.WriteLine("Car engine stopped");
    }

    public void Drive()
    {
        Console.WriteLine("Car is driving");
    }
}

class Motorcycle : IDrivable
{
    public void StartEngine()
    {
        Console.WriteLine("Motorcycle engine started");
    }

    public void StopEngine()
    {
        Console.WriteLine("Motorcycle engine stopped");
    }

    public void Drive()
    {
        Console.WriteLine("Motorcycle is driving");
    }
}

class Program
{
    static void Main()
    {
        int[] numbers = { 5, 2, 9, 1, 7 };
        Array arr = new Array(numbers);

        arr.Show("Array:");
        Console.WriteLine("Max: " + arr.Max());
        Console.WriteLine("Min: " + arr.Min());
        Console.WriteLine("Avg: " + arr.Avg());
        Console.WriteLine("Search 9: " + arr.Search(9));

        arr.SortAsc();
        arr.Show("Sort increasing:");

        arr.SortDesc();
        arr.Show("Sort decreasing:");

        arr.SortByParam(true);
        arr.Show("SortByParam(true):");

        IShape circle = new Circle(5);
        IShape rectangle = new Rectangle(4, 6);
        IShape triangle = new Triangle(3, 4, 5);

        Console.WriteLine("Circle Area: " + circle.CalculateArea());
        Console.WriteLine("Rectangle Area: " + rectangle.CalculateArea());
        Console.WriteLine("Triangle Area: " + triangle.CalculateArea());

        IDrivable car = new Car();
        car.StartEngine();
        car.Drive();
        car.StopEngine();

        IDrivable moto = new Motorcycle();
        moto.StartEngine();
        moto.Drive();
        moto.StopEngine();
    }
}