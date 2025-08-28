using GestorSolicitud.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorSolicitud.Domain.Repositories
{
    public interface ISolicitudRepository
    {
        Task<Solicitud> AddAsync(Solicitud solicitud);
        Task<Solicitud> UpdateAsync(Solicitud solicitud);
        Task DeleteAsync(Solicitud solicitud);
        Task<IEnumerable<Solicitud>> GetAllAsync();
        Task<IEnumerable<Solicitud>> GetDeletedAsync();
        Task<Solicitud?> GetByIdAsync(int id);
    }
}
