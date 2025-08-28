import { Component, OnInit } from '@angular/core';
import { Solicitud, SolicitudEliminada, SolicitudService } from '../services/solicitud.service';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
@Component({
  selector: 'app-home',
  imports: [CommonModule, FormsModule],
  templateUrl: './home.html',
  styleUrl: './home.css'
})

export class Home implements OnInit {
  //Definir variables
  username: string = 'Invitado';
  solicitudes: Solicitud[] = [];
  solicitudesEliminadas: SolicitudEliminada[] = [];
  verEliminadas = false;
  nuevoDetalle: string = '';

  constructor(private solicitudService: SolicitudService, private router: Router) { }

  //Iniciar
  ngOnInit(): void {
    const usuarioGuardado = localStorage.getItem('usuario');
    if (usuarioGuardado) {
      try {
        const usuarioObj = JSON.parse(usuarioGuardado);
        this.username = usuarioObj.username || 'Invitado';
      } catch {
        this.username = usuarioGuardado; // fallback
      }
    } else {
      this.username = 'Invitado';
    }
    this.cargarSolicitudes();
  }
  //Listar
  cargarSolicitudes() {
    this.solicitudService.obtenerSolicitudesActivas().subscribe(data => {
      this.solicitudes = data;
    });
  }

  cargarSolicitudesEliminadas() {
    this.solicitudService.obtenerSolicitudesEliminadas().subscribe(data => {
      this.solicitudesEliminadas = data;
    });
  }

  toggleEliminadas() {
    this.verEliminadas = !this.verEliminadas;
    if (this.verEliminadas) {
      this.cargarSolicitudesEliminadas();
    } else {
      this.cargarSolicitudes();
    }
  }

  crearSolicitud(): void {
    const detalle = prompt('Ingrese el detalle de la solicitud:');
    if (!detalle) return;

    this.solicitudService.crearSolicitud(detalle)
      .subscribe({
        next: () => this.cargarSolicitudes(),
        error: err => console.error('Error al crear solicitud', err)
      });
  }


  editarSolicitud(id: number) {
    const nuevoDetalle = prompt('Edite el detalle de la solicitud:');
    if (!nuevoDetalle) return;

    this.solicitudService.actualizarSolicitud(id, nuevoDetalle)
      .subscribe({
        next: () => this.cargarSolicitudes(),
        error: err => console.error('Error al editar', err)
      });
  }

  eliminarSolicitud(id: number) {
    const motivo = prompt('Ingrese motivo de eliminación:');
    if (!motivo) return;

    this.solicitudService.eliminarSolicitud(id, motivo)
      .subscribe({
        next: () => this.cargarSolicitudes(),
        error: err => console.error('Error al eliminar', err)
      });
  }

  cerrarSesion(): void {
    localStorage.removeItem('usuario');
    this.router.navigate(['/login']);
  }
}
