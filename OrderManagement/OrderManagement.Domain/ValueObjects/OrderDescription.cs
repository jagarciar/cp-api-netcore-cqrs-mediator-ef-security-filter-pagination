using OrderManagement.Domain.Exceptions;

namespace OrderManagement.Domain.ValueObjects
{
    public record OrderDescription
    {
        public string Value { get; private set; }

        public OrderDescription(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ExceptionDomain("Order description cannot be empty.");
            }
            Value = value.Trim();
        }
    }
}
