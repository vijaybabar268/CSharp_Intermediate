/* Upcasting - Polymophism - new StreamReader(new FileStream()), new StreamReader(new MemoryStream()), new ArrayList(1), new ArrayList("Mosh")
 * Downcasting -
 * AS keyword -
 * IS keyword -
 */
using System.Collections;

namespace UpcastAndDowncast
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Upcasting & Downcasting example");
            // Upcasting - implicit
            Text text = new Text();
            Shape shape = text; 

            text.Width = 200;
            shape.Width = 100;

            Console.WriteLine("text.Width: " + text.Width);
            Console.WriteLine("shape.Width: "+ shape.Width);

            //var reader = new StreamReader(new FileStream("C://temp", FileMode.Open));
            var anotherReader = new StreamReader(new MemoryStream());

            var list = new ArrayList();
            list.Add(1);
            list.Add("Mosh");
            list.Add(new Text());

            // Downcasting - Explicit
            Shape shape1 = new Text();
            Text text1 = (Text) shape1;
            text.FontName = "Roboto";

            // in Desktop application - Button click - object sender

            Console.ReadLine();
        }
    }
}
