using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Interfaces
{
    public interface IPasswordHasher
    {
        public string HashPassword(User user, string password);
        public bool VerifyPassword(User user,string password, string passwordHash);
    }
}
