using GestorSolicitud.Domain.Entities;
using GestorSolicitud.Domain.Repositories;
using GestorSolicitud.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorSolicitud.Infrastructure.Repositories
{
    public class SolicitudRepository : ISolicitudRepository
    {
        private readonly GestorSolicitudDbContext _context;
        public SolicitudRepository(GestorSolicitudDbContext context)
        {
            _context = context;
        }
        public async Task<Solicitud> AddAsync(Solicitud solicitud)
        {
            _context.Solicitudes.Add(solicitud);
            await _context.SaveChangesAsync();
            return solicitud;
        }
        public async Task<Solicitud> UpdateAsync(Solicitud solicitud)
        {
            _context.Solicitudes.Update(solicitud);
            await _context.SaveChangesAsync();
            return solicitud;
        }
        public async Task DeleteAsync(Solicitud solicitud)
        {
            _context.Solicitudes.Update(solicitud); 
            await _context.SaveChangesAsync();
        }
        public async Task<IEnumerable<Solicitud>> GetAllAsync()
        {
            return await _context.Solicitudes
                .Where(s => s.FlgEstado)
                .ToListAsync();
        }
        public async Task<IEnumerable<Solicitud>> GetDeletedAsync()
        {
            return await _context.Solicitudes
                .Where(s => !s.FlgEstado)
                .ToListAsync();
        }
        public async Task<Solicitud?> GetByIdAsync(int id)
        {
            return await _context.Solicitudes
                .FirstOrDefaultAsync(s => s.IdSolicitud == id && s.FlgEstado);
        }
    }
}
