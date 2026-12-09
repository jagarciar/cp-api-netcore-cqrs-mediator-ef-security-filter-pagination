using MediatR;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Queries
{
    public record GetOrderByIdQuery
    (
        Guid Id
    ): IRequest<OrderResponse>;
}
