import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';


export interface Solicitud {
    idSolicitud: number;
    fecRegistro: string;
    idUsuarioRegistro: number;
    codSolicitud: string;
    descDetalle: string;
    flgModificado: number;
}

export interface SolicitudEliminada {
    idSolicitud: number;
    fecEliminacion: string;
    descMotivoEliminacion: string;
    codSolicitud: string;
    idUsuarioRegistro: string;
    idUsuarioEliminacion: string;
    descDetalle: string;
}

@Injectable({
    providedIn: 'root'
})
export class SolicitudService {
    private apiUrl = 'http://localhost:5130/api/Solicitud';

    constructor(private http: HttpClient) { }

    obtenerSolicitudesActivas(): Observable<Solicitud[]> {
        return this.http.get<Solicitud[]>(`${this.apiUrl}`);
    }

    obtenerSolicitudesEliminadas(): Observable<SolicitudEliminada[]> {
        return this.http.get<SolicitudEliminada[]>(`${this.apiUrl}/eliminadas`);
    }

    crearSolicitud(descDetalle: string): Observable<any> {
        const payload = { descDetalle: descDetalle };
        return this.http.post<any>(this.apiUrl, payload);
    }


    actualizarSolicitud(idSolicitud: number, descDetalle: string): Observable<Solicitud> {
        const payload = {
            descDetalle: descDetalle
        };
        return this.http.put<Solicitud>(`${this.apiUrl}/${idSolicitud}`, payload);
    }

    eliminarSolicitud(idSolicitud: number, descMotivoEliminacion: string): Observable<void> {
        const payload = { motivoEliminacion: descMotivoEliminacion };
        return this.http.request<void>('DELETE', `${this.apiUrl}/${idSolicitud}`, { body: payload });
    }


    logout() {
        localStorage.removeItem('token');
    }
}
