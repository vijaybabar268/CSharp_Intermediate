namespace Testability
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime DatePlaced { get; set; }
        public Shippment Shippment { get; set; }
        public float TotalPrice { get; set; }

        public bool IsShipped
        {
            get { return Shippment != null; }
        }
    }
}
