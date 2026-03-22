// Abstract modifier example without using the abstract keyword,
// which can lead to issues if a derived class does not implement the required method.
// In this case, the Rectangle class does not implement the Draw method,
// which can cause runtime errors when trying to call it.

namespace AbstractModifier
{
    public class Shape
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public virtual void Draw()
        {
            // ...
        }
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
        // Here is the problem we accidently left out the implementation
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Abstract modifier example!");

            var shape = new Shape(); // This is not a good idea, we should not be able to create an instance of Shape

            var circle = new Circle();
            circle.Draw();

            var rectangle = new Rectangle();
            rectangle.Draw();

            Console.ReadLine();
        }
    }
}
