namespace TestabilityV2
{
    public interface IShippingCalculator
    {
        float CalculateShipping(Order order);
    }

    public class ShippingCalculator : IShippingCalculator
    {
        public float CalculateShipping(Order order)
        {
            // Calculate shipping cost based on order details
            if (order.TotalPrice <= 30f)
                return order.TotalPrice * 0.1f;

            return 0;
        }
    }

    public class OrderProcessor
    {
        private readonly IShippingCalculator _shippingCalculator;

        public OrderProcessor(IShippingCalculator shippingCalculator)
        {
            _shippingCalculator = shippingCalculator; // Dependency injection of the shipping calculator
        }

        public void Process(Order order)
        {
            if (order.IsShipped)
                throw new InvalidOperationException("Order has already been shipped.");

            order.Shippment = new Shippment
            {
                Cost = _shippingCalculator.CalculateShipping(order),
                ShippingDate = DateTime.Today.AddDays(1)
            };  
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var orderProcessor = new OrderProcessor(new ShippingCalculator());
            var order = new Order { DatePlaced = DateTime.Now, TotalPrice = 30f };

            orderProcessor.Process(order);

            Console.WriteLine("Order Information:");
            Console.WriteLine("order.Id: " + Guid.NewGuid());
            Console.WriteLine("order.TotalPrice: " + order.TotalPrice);
            Console.WriteLine("order.DatePlaced: " + order.DatePlaced);
            Console.WriteLine("order.Shippment.Cost: " + order.Shippment.Cost);
            Console.WriteLine("order.Shippment.ShippingDate: " + order.Shippment.ShippingDate);

            Console.WriteLine();
        }
    }
}
