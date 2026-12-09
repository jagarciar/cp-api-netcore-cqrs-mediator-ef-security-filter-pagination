using OrderManagement.Domain.Enums;
using OrderManagement.Domain.Exceptions;
using OrderManagement.Domain.ValueObjects;

namespace OrderManagement.Domain.Entities
{
    public class Order : Base
    {
        public OrderDescription Description { get; private set; }
        public OrderStatus Status { get; private set; }

        public Order(OrderDescription description)
        {
            Validate(description);
            Description = description;
            Status = OrderStatus.Created;
        }

        public void Update(OrderDescription description)
        {
            Validate(description);
            Description = description;
        }

        private void Validate(OrderDescription description)
        {
            if(description is null)
            {
                throw new ExceptionDomain("Order description cannot be null.");
            }
        }
    }
}
