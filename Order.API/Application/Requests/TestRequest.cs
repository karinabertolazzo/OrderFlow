using MediatR;

namespace Order.API.Application.Requests
{
    public class TestRequest : IRequest<string>
    {
        public Guid UserId { get; set; }
    }
}