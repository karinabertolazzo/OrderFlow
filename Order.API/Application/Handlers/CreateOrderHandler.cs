using MediatR;
using Order.API.Application.Requests;
using Order.API.Domain.Entities;


namespace Order.API.Application.Handlers
{
    public class CreateOrderHandler : IRequestHandler<CreateOrderRequest, string>
    {
        public Task<string> Handle(CreateOrderRequest request, CancellationToken cancellationToken)
        {
            // converter DTO → entidade
            var items = request.Items.Select(i =>
                new OrderItem(i.ProductId, i.Quantity, i.Price)
            ).ToList();

            var order = new OrderEntity(items);

            return Task.FromResult($"Pedido criado: {order.Id} | Total: {order.Total}");
        }
    }
}