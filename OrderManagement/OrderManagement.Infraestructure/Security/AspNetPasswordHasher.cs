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
        private readonly PasswordHasher<object _passwordHasher;

        public AspNetPasswordHasher()
        {
            _passwordHasher = new PasswordHasher<object>();
        }

        public string HashPassword(string password)
        {
            return _passwordHasher.HashPassword(new object(), password);
        }

        public bool VerifyPassword(string password, string passwordHash)
        {
            var result = _passwordHasher.VerifyHashedPassword(new object(), passwordHash, password);
            return result == PasswordVerificationResult.Success;
        }
    }
}
