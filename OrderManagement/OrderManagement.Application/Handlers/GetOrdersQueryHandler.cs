using AutoMapper;
using MediatR;
using OrderManagement.Application.DTOs;
using OrderManagement.Application.Exceptions;
using OrderManagement.Application.Interfaces;
using OrderManagement.Application.Queries;

namespace OrderManagement.Application.Handlers
{
    public class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, PagedResult<OrderResponse>>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;
        public GetOrdersQueryHandler(IOrderRepository orderRepository, IMapper mapper)
        {
            _orderRepository = orderRepository;
            _mapper = mapper;
        }
        public async Task<PagedResult<OrderResponse>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
        {
            if(request.page <= 0 || request.pageSize <= 0)
            {
                throw new ExceptionApplication("Page and PageSize must be greater than zero.");
            }
            var orders = await _orderRepository.GetAllAsync(request.page, request.pageSize, cancellationToken);
            var totalCount = await _orderRepository.GetTotalCountAsync(cancellationToken);
            var orderResponses = _mapper.Map<List<OrderResponse>>(orders);
            return new PagedResult<OrderResponse>(orderResponses, totalCount, request.page, request.pageSize);
        }
    }
}
