
using System;

// Interface
interface Shape
{
    void Draw();
}

// Implementing interface
class Circle : Shape
{
    public void Draw()
    {
        Console.WriteLine("Drawing Circle");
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

    public void ShowData()
    {
        Console.WriteLine("Generic Value: " + data);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Interface example
        Circle c1 = new Circle();
        c1.Draw();

        // Enum example
        Days today = Days.Monday;
        Console.WriteLine("Today is: " + today);

        // Generic class example
        GenericClass<string> g1 = new GenericClass<string>("Pradip Prajapati");
        g1.ShowData();

        Console.ReadLine();
    }
}