using OrderManagement.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace OrderManagement.Domain.Entities
{
    public class User : Base
    {
        public string Username { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public string Role { get; private set; }

        public User(string username, string email, string passwordHash, string role)
        {
            if(string.IsNullOrWhiteSpace(username)) throw new ExceptionDomain("Username cannot be null or empty.");
            if(string.IsNullOrWhiteSpace(email)) throw new ExceptionDomain("Email cannot be null or empty.");
            if(string.IsNullOrWhiteSpace(passwordHash)) throw new ExceptionDomain("PasswordHash cannot be null or empty.");
            if(string.IsNullOrWhiteSpace(role)) throw new ExceptionDomain("Role cannot be null or empty.");

            Username = username.Trim().ToUpper();
            Email = email.Trim().ToUpper();
            PasswordHash = passwordHash.Trim();
            Role = role.Trim();
        }
    }
}
