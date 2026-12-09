using Microsoft.AspNetCore.Identity;
using OrderManagement.Application.Interfaces;
using OrderManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Infraestructure.Security
{
    public class AspNetPasswordHasher : IPasswordHasher
    {
        private readonly PasswordHasher<object> _passwordHasher;
        private readonly object _userContext = new();

        public AspNetPasswordHasher()
        {
            _passwordHasher = new PasswordHasher<object>();
        }

        public string HashPassword(string password)
        {
            return _passwordHasher.HashPassword(_userContext, password);
        }

        public bool VerifyPassword(string password, string passwordHash)
        {
            var result = _passwordHasher.VerifyHashedPassword(_userContext, passwordHash, password);
            return result == PasswordVerificationResult.Success;
        }
    }
}
