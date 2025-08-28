using GestorSolicitud.Domain.Entities;
using GestorSolicitud.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorSolicitud.Application.Handlers
{
    public class CreateUsuarioHandler
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public CreateUsuarioHandler(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }
        public async Task<Usuario> Handle(string nombreUsuario, string contrasenia)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                throw new ArgumentException("El nombre de usuario es obligatorio.");
            if (string.IsNullOrWhiteSpace(contrasenia))
                throw new ArgumentException("La contraseña es obligatoria");

            var usuarioExistente = await _usuarioRepository.GetByUsernameAsync(nombreUsuario);
            if(usuarioExistente != null)
                    throw new InvalidOperationException("El usuario ya existe.");
            var usuario = new Usuario
            {
                DescNombreUsuario = nombreUsuario,
                DescContrasenia = contrasenia
            };
            return await _usuarioRepository.AddAsync(usuario);
        }
    }
}
