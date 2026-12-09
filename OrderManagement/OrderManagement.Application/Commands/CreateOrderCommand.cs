using MediatR;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Commands
{
    public record CreateOrderCommand
    (
        string Description
    ) : IRequest<OrderResponse>;
}
