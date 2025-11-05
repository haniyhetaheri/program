

// Bicycle.cs
using System;

namespace VehicleExample
{
    class Bicycle
    {
        // Fields
        private string _brand;
        private string _color;
        private int _gear;    // تعداد دنده
        private int _price;   // قیمت

        // Constructors
        public Bicycle()
        {
            _brand = "";
            _color = "";
            _gear = 0;
            _price = 0;
        }

        public Bicycle(string b, string c, int g, int p)
        {
            _brand = b;
            _color = c;
            _gear = g;
            _price = p;
        }

        // Properties
        public string Brand
        {
            get { return _brand; }
            set { _brand = value; }
        }

        public string Color
        {
            get { return _color; }
            set { _color = value; }
        }

        public int Gear
        {
            get { return _gear; }
            set { if (value > 0) _gear = value; }
        }

        public int Price
        {
            get { return _price; }
            set { _price = value; }
        }

        // Methods
        public void Ride()
        {
            Console.WriteLine("The bicycle is riding!");
        }

        public void Stop()
        {
            Console.WriteLine("The bicycle is stopped!");
        }

        public string ShowBicycle()
        {
            string result = "Brand: " + _brand + "  Color: " + _color + "  Gear: " + _gear + "  Price: $" + _price;
            return result;
        }
    }
}



// Program.cs

namespace VehicleExample
{
    class Program
    {
        static void Main(string[] args)
        {
            Bicycle myBicycle1 = new Bicycle();
            Bicycle myBicycle2 = new Bicycle("Giant", "Red", 18, 1200);

            Console.WriteLine("Initial myBicycle1: " + myBicycle1.ShowBicycle());
            Console.WriteLine("Initial myBicycle2: " + myBicycle2.ShowBicycle());

            // set properties for myBicycle1
            myBicycle1.Brand = "Trek";
            myBicycle1.Color = "Blue";
            myBicycle1.Gear = 21;
            myBicycle1.Price = 1500;

            Console.WriteLine("After setting myBicycle1: " + myBicycle1.ShowBicycle());
            Console.WriteLine("myBicycle2 still: " + myBicycle2.ShowBicycle());

            // Assign reference
            myBicycle1 = myBicycle2;

            Console.WriteLine("After assignment myBicycle1 = myBicycle2:");
            Console.WriteLine("myBicycle1: " + myBicycle1.ShowBicycle());
            Console.WriteLine("myBicycle2: " + myBicycle2.ShowBicycle());

            Console.ReadKey();
        }
    }
}