using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorSolicitud.Domain.Entities
{
    public class Solicitud
    {
        public int IdSolicitud { get; set; }

        public DateTime FecRegistro { get; set; }

        public int IdUsuarioRegistro { get; set; }

        public string CodSolicitud { get; set; } = null!;

        public string DescDetalle { get; set; }

        public bool FlgModificado { get; set; }

        public DateTime? FecModificacion { get; set; }

        public DateTime? FecEliminacion { get; set; }

        public string? DescMotivoEliminacion { get; set; }

        public int? IdUsuarioEliminacion { get; set; }
        public bool FlgEstado { get; set; }

        public virtual Usuario? IdUsuarioEliminacionNavigation { get; set; }

        public virtual Usuario? IdUsuarioRegistroNavigation { get; set; } = null!;
    }
}
