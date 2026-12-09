using MediatR;
using OrderManagement.Application.Commands;
using OrderManagement.Application.Exceptions;
using OrderManagement.Application.Interfaces;

namespace OrderManagement.Application.Handlers
{
    public class DeleteOrderCommandHandler : IRequestHandler<DeleteOrderCommand, bool>
    {
        private readonly IOrderRepository _orderRepository;

        public DeleteOrderCommandHandler(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<bool> Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepository.GetByIdAsync(request.Id, cancellationToken);
            if(order is null)
            {
                throw new ExceptionApplication($"Order with Id {request.Id} not found.");
            }
            await _orderRepository.DeleteAsync(order.Id, cancellationToken);
            return true;
        }
    }
}
