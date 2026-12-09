using MediatR;
using OrderManagement.Application.DTOs;

namespace OrderManagement.Application.Commands
{
    public record LoginCommand
    (
        string Username,
        string Password
    ) : IRequest<LoginResponse>;
}
