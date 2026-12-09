using MediatR;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Queries
{
    public record GetOrdersQuery ( int page = 1, int pageSize = 10): IRequest<PagedResult<OrderResponse>>;    
}
