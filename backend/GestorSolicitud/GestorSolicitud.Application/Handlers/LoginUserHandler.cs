using GestorSolicitud.Application.DTOs;
using GestorSolicitud.Domain.Entities;
using GestorSolicitud.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorSolicitud.Application.Handlers
{
    public class LoginUserHandler
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPasswordHasher _passwordHasher;
        public LoginUserHandler(IUsuarioRepository usuarioRepository, IPasswordHasher passwordHasher)
        {
            _usuarioRepository = usuarioRepository;
            _passwordHasher = passwordHasher;
        }
        public async Task<Usuario?> Handle(LoginDto dto)
        {
            var user = await _usuarioRepository.GetByUsernameAsync(dto.DescNombreUsuario);
            if (user == null)
                return null;
            bool isPasswordValid = _passwordHasher.VerifyPassword(user.DescContrasenia, dto.DescContrasenia);

            return isPasswordValid ? user : null;
        }
    }
}
