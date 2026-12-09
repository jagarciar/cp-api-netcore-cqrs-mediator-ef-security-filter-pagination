using MediatR;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Commands
{
    public record UpdateOrderCommand
    (
        Guid Id,
        string Description
    ) : IRequest<OrderResponse>;
}
