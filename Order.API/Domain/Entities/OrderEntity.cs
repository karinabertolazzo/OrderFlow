namespace Order.API.Domain.Entities
{
    public class OrderEntity
    {
        public Guid Id { get; private set; }
        public List<OrderItem> Items { get; private set; }
        public decimal Total { get; private set; }

        public OrderEntity(List<OrderItem> items)
        {
            Id = Guid.NewGuid();
            Items = items;
            Total = items.Sum(i => i.Total);
        }
    }
}