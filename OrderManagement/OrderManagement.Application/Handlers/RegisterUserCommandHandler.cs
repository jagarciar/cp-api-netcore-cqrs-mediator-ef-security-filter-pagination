using MediatR;
using OrderManagement.Application.Commands;
using OrderManagement.Application.Exceptions;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Application.Handlers
{
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, bool>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<bool> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var existingUser = await _userRepository.GetByUsernameAsync(request.Username, cancellationToken);
            if(existingUser != null)
            {
                throw new ExceptionApplication($"User with username {request.Username} already exists.");
            }
            existingUser = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (existingUser != null)
            {
                throw new ExceptionApplication($"User with email {request.Username} already exists.");
            }
            var passwordHash = _passwordHasher.HashPassword(request.Password);
            var user = new User(request.Username, request.Email, passwordHash, "Admin");
            await _userRepository.AddAsync(user, cancellationToken);
            return true;
        }
    }
}
