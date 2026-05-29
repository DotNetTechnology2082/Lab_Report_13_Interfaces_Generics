using System;

// Interface
interface Shape
{
    void Draw();
}

// Class implementing interface
class Circle : Shape
{
    public void Draw()
    {
        Console.WriteLine("Drawing a Circle");
    }
}

// Enum for days
enum Days
{
    Sunday,
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday
}

// Generic class
class GenericClass<T>
{
    private T data;

    public GenericClass(T value)
    {
        data = value;
    }

    public void Show()
    {
        Console.WriteLine("Stored Value: " + data);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Interface implementation
        Shape s = new Circle();
        s.Draw();

        // Enum usage
        Days today = Days.Tuesday;
        Console.WriteLine("Today is: " + today);

        // Generic class with integer
        GenericClass<int> obj1 = new GenericClass<int>(1000);
        obj1.Show();

        // Generic class with string
        GenericClass<string> obj2 = new GenericClass<string>("Hello C#");
        obj2.Show();

        Console.ReadLine();
    }
}