namespace InheritanceDemoV3
{
    public class Vehicle
    {
        private readonly string _registrationNumber;

        public Vehicle(string registrationNumber)
        {
            _registrationNumber = registrationNumber;

            Console.WriteLine("Base class constructor invoke: " + _registrationNumber);
        }
    }
}
