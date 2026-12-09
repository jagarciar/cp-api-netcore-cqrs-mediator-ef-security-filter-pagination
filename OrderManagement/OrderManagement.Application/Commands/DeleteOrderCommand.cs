using MediatR;

namespace OrderManagement.Application.Commands
{
    public record DeleteOrderCommand
    (
        Guid Id
    ) : IRequest<bool>;
}
