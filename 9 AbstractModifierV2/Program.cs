// Abstract classes and methods in C#.
// In this example, we have an abstract class called Shape with two properties, Width and Height, and an abstract method called Draw.
// The Circle and Rectangle classes inherit from the Shape class and provide their own implementation of the Draw method.
// In the Main method, we create instances of Circle and Rectangle and call their Draw methods to demonstrate polymorphism.

namespace AbstractModifierV2
{
    public abstract class Shape
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public abstract void Draw();
    }

    public class Circle : Shape
    {
        public override void Draw()
        {
            Console.WriteLine("Draw a circle");
        }
    }

    public class Rectangle : Shape
    {
        public override void Draw()
        {
            Console.WriteLine("Draw a rectangle");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Abstract modifier example v2!");

            // var shape = new Shape(); Error: Cannot create an instance of the abstract class 'Shape'

            var circle = new Circle();
            circle.Draw();

            var rectangle = new Rectangle();
            rectangle.Draw();

            Console.ReadLine();
        }
    }
}
