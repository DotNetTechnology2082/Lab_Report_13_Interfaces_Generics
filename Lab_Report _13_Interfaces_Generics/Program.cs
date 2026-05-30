using System;

namespace LabReport13
{
    // Interface
    interface IShape
    {
        void Draw();
    }

    // Class implementing interface
    class Circle : IShape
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

    // Generic class
    class Box<T>
    {
        private T item;

        public void SetItem(T item)
        {
            this.item = item;
        }

        public T GetItem()
        {
            return item;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Interface implementation
            IShape shape = new Circle();
            shape.Draw();

            // Enum usage
            Console.WriteLine("\nEnum Example:");
            Days today = Days.Friday;
            Console.WriteLine("Today is: " + today);

            // Generic class usage
            Console.WriteLine("\nGeneric Class Example:");
            Box<int> intBox = new Box<int>();
            intBox.SetItem(100);
            Console.WriteLine("Integer Value: " + intBox.GetItem());

            Box<string> stringBox = new Box<string>();
            stringBox.SetItem("Hello C#");
            Console.WriteLine("String Value: " + stringBox.GetItem());

            Console.WriteLine("\nEnd of Program");
        }
    }
}