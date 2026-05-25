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

// Enum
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

// Generic Class
class GenericClass<T>
{
    private T data;

    public GenericClass(T value)
    {
        data = value;
    }

    public void Display()
    {
        Console.WriteLine("Stored Value: " + data);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Interface Example
        Shape shape = new Circle();
        shape.Draw();

        // Enum Example
        Days today = Days.Monday;
        Console.WriteLine("Today is: " + today);

        // Generic Class Example
        GenericClass<int> intObj = new GenericClass<int>(100);
        intObj.Display();

        GenericClass<string> strObj = new GenericClass<string>("Hello C#");
        strObj.Display();
    }
}