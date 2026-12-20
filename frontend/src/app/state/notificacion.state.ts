import { Injectable, signal } from '@angular/core';

export interface NotificacionUi {
  tipo: 'error' | 'exito' | 'info';
  titulo: string;
  mensaje: string;
}

@Injectable({ providedIn: 'root' })
export class NotificacionState {
  private readonly _notificacion = signal<NotificacionUi | null>(null);
  readonly notificacion = this._notificacion.asReadonly();

  mostrarError(titulo: string, mensaje: string): void {
    this._notificacion.set({ tipo: 'error', titulo, mensaje });
  }

  mostrarExito(titulo: string, mensaje: string): void {
    this._notificacion.set({ tipo: 'exito', titulo, mensaje });
  }

  mostrarInfo(titulo: string, mensaje: string): void {
    this._notificacion.set({ tipo: 'info', titulo, mensaje });
  }

  limpiar(): void {
    this._notificacion.set(null);
  }
}
