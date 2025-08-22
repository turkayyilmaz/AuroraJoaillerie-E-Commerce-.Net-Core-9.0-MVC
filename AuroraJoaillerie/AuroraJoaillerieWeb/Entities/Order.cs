namespace AuroraJoaillerieWeb.Entities
{
    public class Order
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string Name { get; set; } = null!;
        public string City { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string AdressLine { get; set; } = null!;
        public List<OrderItem> OrderItems { get; set; }
    }
}
