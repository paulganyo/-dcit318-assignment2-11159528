// See https://aka.ms/new-console-template for more information
using System;
namespace ShapeAbstractDemo
{
    // Abstract base class Shape
    public abstract class Shape
    {
        // Abstract method that must be implemented by derived classes
        public abstract double GetArea();

        // Optional: Virtual method that can be overridden
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"This is a {GetType().Name} with area: {GetArea():F2}");
        }
    }

    // Derived class Circle that inherits from Shape
    public class Circle : Shape
    {
        private double radius;

        // Constructor
        public Circle(double radius)
        {
            this.radius = radius;
        }

        // Property for radius
        public double Radius
        {
            get { return radius; }
            set { radius = value; }
        }

        // Implementation of the abstract GetArea method
        public override double GetArea()
        {
            return Math.PI * radius * radius;
        }

        // Override DisplayInfo to provide specific information
        public override void DisplayInfo()
        {
            Console.WriteLine($"Circle with radius {radius:F2} has area: {GetArea():F2}");
        }
    }

    // Derived class Rectangle that inherits from Shape
    public class Rectangle : Shape
    {
        private double width;
        private double height;

        // Constructor
        public Rectangle(double width, double height)
        {
            this.width = width;
            this.height = height;
        }

        // Properties for width and height
        public double Width
        {
            get { return width; }
            set { width = value; }
        }

        public double Height
        {
            get { return height; }
            set { height = value; }
        }

        // Implementation of the abstract GetArea method
        public override double GetArea()
        {
            return width * height;
        }

        // Override DisplayInfo to provide specific information
        public override void DisplayInfo()
        {
            Console.WriteLine($"Rectangle with width {width:F2} and height {height:F2} has area: {GetArea():F2}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Abstract Classes and Methods Demo ===\n");

            // Create instances of Circle and Rectangle
            Circle circle1 = new Circle(5.0);
            Circle circle2 = new Circle(3.5);
            
            Rectangle rectangle1 = new Rectangle(4.0, 6.0);
            Rectangle rectangle2 = new Rectangle(2.5, 8.0);

            // Display areas using the GetArea method
            Console.WriteLine("=== Individual Shape Areas ===");
            Console.WriteLine($"Circle 1 (radius {circle1.Radius}): Area = {circle1.GetArea():F2}");
            Console.WriteLine($"Circle 2 (radius {circle2.Radius}): Area = {circle2.GetArea():F2}");
            Console.WriteLine($"Rectangle 1 ({rectangle1.Width} x {rectangle1.Height}): Area = {rectangle1.GetArea():F2}");
            Console.WriteLine($"Rectangle 2 ({rectangle2.Width} x {rectangle2.Height}): Area = {rectangle2.GetArea():F2}");

            // Demonstrate polymorphism with abstract base class references
            Console.WriteLine("\n=== Polymorphism with Abstract Base Class ===");
            Shape[] shapes = { circle1, circle2, rectangle1, rectangle2 };

            double totalArea = 0;
            for (int i = 0; i < shapes.Length; i++)
            {
                Console.WriteLine($"Shape {i + 1}:");
                shapes[i].DisplayInfo();
                totalArea += shapes[i].GetArea();
            }

            Console.WriteLine($"\nTotal area of all shapes: {totalArea:F2}");

            // Demonstrate that you cannot instantiate an abstract class
            Console.WriteLine("\n=== Note ===");
            Console.WriteLine("Abstract classes cannot be instantiated directly.");
            Console.WriteLine("You must create instances of concrete derived classes.");
            
            // This would cause a compilation error:
            // Shape shape = new Shape(); // Error: Cannot create an instance of abstract class

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}