using GestorSolicitud.Domain.Entities;
using GestorSolicitud.Domain.Repositories;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorSolicitud.Infrastructure.Repositories
{
    public class PasswordHasherRepository : IPasswordHasher
    {
        private readonly PasswordHasher<Usuario> _passwordHasher = new();
        public string HashPassword(string password)
        {
            var dummyUser = new Usuario(); 
            return _passwordHasher.HashPassword(dummyUser, password);
        }

        public bool VerifyPassword(string hashedPassword, string providedPassword)
        {
            var dummyUser = new Usuario();
            var result = _passwordHasher.VerifyHashedPassword(dummyUser, hashedPassword, providedPassword);
            return result == PasswordVerificationResult.Success;
        }
    }
}
