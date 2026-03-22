// Method Overriding - Poorly written code

namespace MethodOverriding
{
    public class Shape
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public Position Position { get; set; }
        public ShapeType Type { get; set; }
    }

    public class Canvas
    {
        public void DrawShapes(List<Shape> shapes)
        {
            foreach (var shape in shapes)
            {
                switch (shape.Type)
                {
                    case ShapeType.Circle:
                        Console.WriteLine("Draw a circle.");
                        break;

                    case ShapeType.Rectangle:
                        Console.WriteLine("Draw a rectangle.");
                        break;

                    case ShapeType.Triangle:
                        Console.WriteLine("Draw a triangle.");
                        break;
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Method overriding example - Written in poorly way code");

            var shapes = new List<Shape>();
            shapes.Add(new Shape { Type = ShapeType.Circle });
            shapes.Add(new Shape { Type = ShapeType.Rectangle });
            shapes.Add(new Shape { Type = ShapeType.Triangle });

            var canvas = new Canvas();
            canvas.DrawShapes(shapes);

            Console.ReadLine();
        }
    }
}
