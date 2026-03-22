namespace InheritanceDemoV3
{
    public class Car : Vehicle 
    {
        public Car(string registrationNumber) : base(registrationNumber)
        {
            Console.WriteLine("Derrived class constructor invoke: "+ registrationNumber);
        }
    }
}
