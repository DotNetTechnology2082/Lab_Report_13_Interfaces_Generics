using System;

// Interface
interface Shape
{
    void Area();
}

// Implementing interface
class Rectangle : Shape
{
    int length;
    int width;

    public Rectangle(int l, int w)
    {
        length = l;
        width = w;
    }

    public void Area()
    {
        Console.WriteLine("Rectangle Area: " + (length * width));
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
class GenericDisplay<T>
{
    T data;

    public GenericDisplay(T value)
    {
        data = value;
    }

    public void Show()
    {
        Console.WriteLine("Value: " + data);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Interface implementation
        Shape s = new Rectangle(10, 5);
        s.Area();

        Console.WriteLine();

        // Enum usage
        Days today = Days.Monday;
        Console.WriteLine("Today is: " + today);

        Console.WriteLine();

        // Generic class usage
        GenericDisplay<int> intObj = new GenericDisplay<int>(100);
        intObj.Show();

        GenericDisplay<string> stringObj = new GenericDisplay<string>("Tashi Sherpa");
        stringObj.Show();

        Console.ReadLine();
    }
}