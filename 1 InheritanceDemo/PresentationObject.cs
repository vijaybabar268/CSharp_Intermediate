namespace InheritanceDemo
{
    public class PresentationObject
    {
        public int Width { get; set; }
        public int Height { get; set; }

        public PresentationObject()
        {
            Console.WriteLine("PresentationObject is being initialized.");
        }

        public void Copy()
        {
            Console.WriteLine("Object copied to clipboard.");
        }

        public void Duplicate()
        {
            Console.WriteLine("Object was duplicated.");
        }
    }
}
