using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorSolicitud.Application.DTOs
{
    public class RegisterDto
    {
        public string DescNombreUsuario { get; set; } = null!;
        public string DescContrasenia { get; set; } = null!;
    }
}
