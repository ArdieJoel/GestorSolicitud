using GestorSolicitud.Application.DTOs;
using GestorSolicitud.Domain.Entities;
using GestorSolicitud.Domain.Repositories;

namespace GestorSolicitud.API.Controllers
{
    public class RegisterUserHandler
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPasswordHasher _passwordHasher;
        public RegisterUserHandler(IUsuarioRepository usuarioRepository, IPasswordHasher passwordHasher)
        {
            _usuarioRepository = usuarioRepository;
            _passwordHasher = passwordHasher;
        }
        public async Task<Usuario> Handle(RegisterDto dto)
        {
            // Validar si ya existe usuario
            var existingUser = await _usuarioRepository.GetByUsernameAsync(dto.DescNombreUsuario);
            if (existingUser != null)
                throw new Exception("El usuario ya existe");

            var usuario = new Usuario
            {
                DescNombreUsuario = dto.DescNombreUsuario,
                DescContrasenia = _passwordHasher.HashPassword(dto.DescContrasenia)
            };

            return await _usuarioRepository.AddAsync(usuario);
        }
    }
}
