using MediatR;
using OrderManagement.Application.DTOs;
using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.Queries
{
    public record GetOrdersByStatusQuery
    (
        OrderStatus status
    ):IRequest<List<OrderResponse>>;
}
