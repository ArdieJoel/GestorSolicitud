using GestorSolicitud.Application.DTOs;
using GestorSolicitud.Domain.Entities;
using GestorSolicitud.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestorSolicitud.Application.Services
{
    public class SolicitudService
    {
        private readonly ISolicitudRepository _repository;
        public SolicitudService(ISolicitudRepository repository)
        {
            _repository = repository;
        }
        public async Task<Solicitud> CrearSolicitud(SolicitudCreateDto dto, int userId)
        {
            var nuevaSolicitud = new Solicitud
            {
                DescDetalle = dto.DescDetalle,
                IdUsuarioRegistro = userId,
            };
            return await _repository.AddAsync(nuevaSolicitud);
        }              
            
        public async Task<Solicitud> ActualizarSolicitud(int id, SolicitudUpdateDto dto, int userId)
        {
            var solicitud = await _repository.GetByIdAsync(id);
            if (solicitud == null) return null;            

            solicitud.DescDetalle = dto.DescDetalle;
            solicitud.IdUsuarioRegistro = userId;
            solicitud.FecModificacion = DateTime.Now;
            solicitud.FlgModificado = true;

            return await _repository.UpdateAsync(solicitud);
        }
 
        public async Task EliminarSolicitud(int id, string motivoEliminacion, int idUsuarioEliminacion)
        {
            var solicitud = await _repository.GetByIdAsync(id);
            if (solicitud == null) 
                throw new KeyNotFoundException("Solicitud no encontrada");

            solicitud.FlgEstado = false;
            solicitud.DescMotivoEliminacion = motivoEliminacion;
            solicitud.FecEliminacion = DateTime.Now;
            solicitud.IdUsuarioEliminacion = idUsuarioEliminacion;

            await _repository.DeleteAsync(solicitud);
        }

        public Task<IEnumerable<Solicitud>> ObtenerSolicitudes()
            => _repository.GetAllAsync();

        public Task<IEnumerable<Solicitud>> ObtenerEliminadas()
            => _repository.GetDeletedAsync();

        public Task<Solicitud?> ObtenerPorId(int id)
            => _repository.GetByIdAsync(id);
    }
}
