/* Inheritance (is-a) relationship example
 
 * Benefits
 * 1. Reuse code
 * 2. Polymorphic behaviour
 * 3. Easy to understand 
 
 * Disadvantages
 * 1. Tight coupled
 */

namespace InheritanceDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Inheritance relationship example.\n");

            var text = new Text();
            text.Width = 100;
            text.Copy();
            text.AddHyperlink("www.google.com");
            
            Console.WriteLine("");

            var image = new Image();
            image.Title = "Test";
            image.Copy();

            Console.ReadLine();
        }
    }
}
