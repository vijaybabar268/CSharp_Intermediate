namespace InheritanceDemo
{
    public class Image : PresentationObject
    {
        public string Title { get; set; }

        public Image()
        {
            Console.WriteLine("Image is being initialized.");
        }
    }
}
