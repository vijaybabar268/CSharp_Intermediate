namespace Classes
{
    public class Person
    {
        public string Name;

        public void Introduce(string to)
        {
            Console.WriteLine("Hi {0}, I am {1}!", to, Name);
        }

        public static Person Parse(string name)
        {
            var person = new Person();
            person.Name = name;

            return person;
        }
    }
    
    class Program
    {
        static void Main(string[] args)
        {
            //var person = new Person();
            //person.Name = "John";
            //person.Introduce("Mosh");

            var p = Person.Parse("John");
            p.Introduce("Mosh");
        }
    }
}
