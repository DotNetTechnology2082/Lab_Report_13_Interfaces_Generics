using System;

// Interface
interface Shape
{
    void Draw();
}

// Implementing Interface
class Circle : Shape
{
    public void Draw()
    {
        Console.WriteLine("Drawing Rectangle");
    }
}

// Enum
enum Days
{
    Sunday, Monday, Tuesday, Wednesday, Thursday, Friday, Saturday
}

// Generic Class
class Box<T>
{
    public T value;

    public void Show()
    {
        Console.WriteLine("Value: " + value);
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Interface example
        Shape s = new Circle();
        s.Draw();

        // Enum example
        Days d = Days.Sunday;
        Console.WriteLine("Day: " + d);

        // Generic example
        Box<int> intBox = new Box<int>();
        intBox.value = 500;
        intBox.Show();

        Box<string> strBox = new Box<string>();
        strBox.value = "Good morning from Generics";
        strBox.Show();

        Console.ReadLine();
    }
}