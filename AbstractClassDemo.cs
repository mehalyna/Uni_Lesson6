namespace Uni_Lesson6
{
    // Abstract Class Demo
    // Abstract classes cannot be instantiated and can contain abstract methods
    // that must be implemented by derived classes

    public abstract class Shape
    {
        public string Name { get; set; }
        public string Color { get; set; }

        protected Shape(string name, string color)
        {
            Name = name;
            Color = color;
        }

        // Abstract method - must be implemented by derived classes
        public abstract double CalculateArea();

        // Abstract method
        public abstract double CalculatePerimeter();

        // Concrete method - can be inherited as-is
        public void DisplayInfo()
        {
            Console.WriteLine($"Shape: {Name}");
            Console.WriteLine($"Color: {Color}");
            Console.WriteLine($"Area: {CalculateArea():F2}");
            Console.WriteLine($"Perimeter: {CalculatePerimeter():F2}");
        }
    }

    public class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(string color, double width, double height) 
            : base("Rectangle", color)
        {
            Width = width;
            Height = height;
        }

        public override double CalculateArea()
        {
            return Width * Height;
        }

        public override double CalculatePerimeter()
        {
            return 2 * (Width + Height);
        }
    }

    public class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(string color, double radius) 
            : base("Circle", color)
        {
            Radius = radius;
        }

        public override double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override double CalculatePerimeter()
        {
            return 2 * Math.PI * Radius;
        }
    }

    public class Triangle : Shape
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }

        public Triangle(string color, double sideA, double sideB, double sideC) 
            : base("Triangle", color)
        {
            SideA = sideA;
            SideB = sideB;
            SideC = sideC;
        }

        public override double CalculateArea()
        {
            // Using Heron's formula
            double s = (SideA + SideB + SideC) / 2;
            return Math.Sqrt(s * (s - SideA) * (s - SideB) * (s - SideC));
        }

        public override double CalculatePerimeter()
        {
            return SideA + SideB + SideC;
        }
    }

    public static class AbstractClassDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== Abstract Class Demo ===\n");

            // Cannot instantiate abstract class:
            // Shape shape = new Shape("Generic", "Red"); // This would cause an error

            Shape rectangle = new Rectangle("Blue", 5, 3);
            rectangle.DisplayInfo();
            Console.WriteLine();

            Shape circle = new Circle("Red", 4);
            circle.DisplayInfo();
            Console.WriteLine();

            Shape triangle = new Triangle("Green", 3, 4, 5);
            triangle.DisplayInfo();
            Console.WriteLine();

            // Polymorphism with abstract classes
            List<Shape> shapes = new List<Shape>
            {
                new Rectangle("Yellow", 6, 4),
                new Circle("Purple", 3),
                new Triangle("Orange", 5, 5, 5)
            };

            Console.WriteLine("All shapes:");
            foreach (var shape in shapes)
            {
                Console.WriteLine($"{shape.Name} - Area: {shape.CalculateArea():F2}");
            }
            Console.WriteLine();
        }
    }
}
