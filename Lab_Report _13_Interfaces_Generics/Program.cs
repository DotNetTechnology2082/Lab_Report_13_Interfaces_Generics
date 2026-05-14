using System;

// Interface
interface IShape
{
    void Draw();
}

// Class implementing the interface
class Circle : IShape
{
    public void Draw()
    {
        Console.WriteLine("Drawing a Circle");
    }
}

// Enum for days
enum Day
{
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday,
    Sunday
}

// Generic class
class Box<T>
{
    private T value;

    public Box(T value)
    {
        this.value = value;
    }

    public T GetValue()
    {
        return value;
    }
}

class Program
{
    static void Main()
    {
        // Interface and implementation
        IShape shape = new Circle();
        shape.Draw();

        // Enum usage
        Day today = Day.Monday;
        Console.WriteLine("Today is: " + today);

        // Generic class usage
        Box<string> stringBox = new Box<string>("Hello Generics");
        Console.WriteLine("Box contains: " + stringBox.GetValue());

        Box<int> intBox = new Box<int>(100);
        Console.WriteLine("Box contains: " + intBox.GetValue());
    }
}