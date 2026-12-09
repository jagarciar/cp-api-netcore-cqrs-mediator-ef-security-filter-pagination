using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Infraestructure.Persistence
{
    public class UserRepository : IUserRepository
    {
        private readonly List<User> _users = new List<User>();

        public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        {
            var user = _users.FirstOrDefault(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            return await Task.FromResult(user);
        }

        public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
        {
            var user = _users.FirstOrDefault(x => x.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            return await Task.FromResult(user);
        }

        public async Task<User> AddAsync(User user, CancellationToken cancellationToken)
        {
            var existingUser = _users.FirstOrDefault(x => x.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase) || x.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase));  
            if(existingUser != null)
            {
                throw new Exception("User with the same username or email already exists.");
            }
            _users.Add(user);
            return await Task.FromResult(user);
        }
    }
}
