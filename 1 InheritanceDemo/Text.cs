namespace InheritanceDemo
{
    public class Text : PresentationObject
    {        
        public int FontSize { get; set; }
        public string FontName { get; set; }

        public Text()
        {
            Console.WriteLine("Text is being initialized.");
        }

        public void AddHyperlink(string url)
        {
            Console.WriteLine("We added a link "+ url);
        }

        public void Copy()
        {
            Console.WriteLine("Object copied to clipboard 2.");
        }
    }
}
