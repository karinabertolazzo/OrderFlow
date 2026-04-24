using MediatR;
using Order.API.Application.Requests;

namespace Order.API.Application.Handlers
{
    public class TestHandler : IRequestHandler<TestRequest, string>
    {
        public Task<string> Handle(TestRequest request, CancellationToken cancellationToken)
        {
            return Task.FromResult($"Usuário recebido: {request.UserId}");
        }
    }
}