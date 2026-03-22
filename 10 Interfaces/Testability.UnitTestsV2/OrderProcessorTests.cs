using TestabilityV2;

namespace Testability.UnitTestsV2
{
    [TestClass]
    public class OrderProcessorTests
    {
        // METHODNAME_CONDITION_EXPECTATION

        [TestMethod]
        public void Process_OrderIsAlreadyShipped_ThrowsAnException()
        {
            var orderProcessor = new OrderProcessor(new FakeShippingCalculator());
            var order = new Order
            {
                Shippment = new Shippment()
            };

            Assert.ThrowsException<InvalidOperationException>(() => orderProcessor.Process(order));
        }

        // METHODNAME_CONDITION_EXPECTATION

        [TestMethod]
        public void Process_OrderIsNotShipped_ShouldSetShippmentPropertyOfTheOrder()
        {
            var orderProcessor = new OrderProcessor(new FakeShippingCalculator());
            var order = new Order();

            orderProcessor.Process(order);

            Assert.IsTrue(order.IsShipped);
            Assert.AreEqual(0, order.Shippment.Cost);
            Assert.AreEqual(DateTime.Today.AddDays(1), order.Shippment.ShippingDate);
        }
    }

    public class FakeShippingCalculator : IShippingCalculator
    {
        public float CalculateShipping(Order order)
        {
            return 0; // Return a fixed shipping cost for testing purposes
        }
    }
}
