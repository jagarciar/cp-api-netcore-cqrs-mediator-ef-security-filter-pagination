using MediatR;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Queries
{
    public record GetOrdersQuery : IRequest<List<OrderResponse>>;    
}
