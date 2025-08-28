using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorSolicitud.Domain.Entities
{
    public class Usuario
    {
        public int IdUsuario { get; set; }

        public string DescNombreUsuario { get; set; } = null!;

        public string DescContrasenia { get; set; } = null!;

        public virtual ICollection<Solicitud> TSolicitudIdUsuarioEliminacionNavigations { get; set; } = new List<Solicitud>();

        public virtual ICollection<Solicitud> TSolicitudIdUsuarioRegistroNavigations { get; set; } = new List<Solicitud>();
    }
}
