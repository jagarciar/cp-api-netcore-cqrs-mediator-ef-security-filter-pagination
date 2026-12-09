using OrderManagement.Domain.Enums;

namespace OrderManagement.Application.DTOs
{
    public class OrderResponse
    {
        public Guid Id { get; set; }
        public string Description { get; set; }
        public OrderStatus Status { get; set; }
    }
}
