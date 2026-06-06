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
        Console.WriteLine("Drawing Circle");
    }
}

// Enum for Days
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
        Console.WriteLine("Generic Value: " + data);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Interface Implementation
        Circle c1 = new Circle();
        c1.Draw();

        // Enum Example
        Days today = Days.Monday;
        Console.WriteLine("Today is: " + today);

        // Generic Class Example
        GenericClass<string> obj1 = new GenericClass<string>("Rahul");
        obj1.Display();

        Console.ReadLine();
    }
}