using OrderManagement.Application.DTOs;
using OrderManagement.Domain.Entities;

namespace OrderManagement.Application.Interfaces
{
    public interface ITokenService
    {
        LoginResponse GenerateToken(User user);
    }
}
