import { computed, effect, Injectable, signal } from '@angular/core';
import { environment } from '../../environments/environment';
import type { LoginResponse } from '../utils/models/logistica.models';

const STORAGE_KEY = environment.authStorageKey;

function cargarSesionInicial(): LoginResponse | null {
  try {
    const raw = sessionStorage.getItem(STORAGE_KEY);
    if (!raw) return null;
    const sesion = JSON.parse(raw) as LoginResponse;
    if (!sesion?.token || !sesion.expiraUtc) return null;
    if (new Date(sesion.expiraUtc).getTime() <= Date.now()) {
      sessionStorage.removeItem(STORAGE_KEY);
      return null;
    }
    return sesion;
  } catch {
    sessionStorage.removeItem(STORAGE_KEY);
    return null;
  }
}

@Injectable({ providedIn: 'root' })
export class AuthState {
  private readonly _sesion = signal<LoginResponse | null>(cargarSesionInicial());
  private readonly _sesionExpirando = signal<boolean>(false);

  readonly sesion = this._sesion.asReadonly();
  readonly sesionExpirando = this._sesionExpirando.asReadonly();
  readonly token = computed(() => this._sesion()?.token ?? null);
  readonly nombreCompleto = computed(() => this._sesion()?.nombreCompleto ?? '');
  readonly nombreUsuario = computed(() => this._sesion()?.nombreUsuario ?? '');
  readonly rol = computed(() => this._sesion()?.rol ?? '');

  readonly estaAutenticado = computed(() => {
    const actual = this._sesion();
    if (!actual?.token) return false;
    return new Date(actual.expiraUtc).getTime() > Date.now();
  });

  constructor() {
    // Sincronización reactiva de la sesión en sessionStorage usando effect()
    effect(() => {
      const actual = this._sesion();
      if (actual) {
        sessionStorage.setItem(STORAGE_KEY, JSON.stringify(actual));
      } else {
        sessionStorage.removeItem(STORAGE_KEY);
      }
    });
  }

  establecerSesion(respuesta: LoginResponse): void {
    this._sesionExpirando.set(false);
    this._sesion.set(respuesta);
  }

  cerrarSesion(): void {
    this._sesion.set(null);
  }

  /**
   * Inicia una única transición controlada de cierre de sesión por HTTP 401
   * evitando disparos duplicados cuando hay múltiples peticiones paralelas.
   */
  iniciarCierrePorExpiracion(): boolean {
    if (this._sesionExpirando()) {
      return false;
    }
    this._sesionExpirando.set(true);
    this._sesion.set(null);
    return true;
  }

  finalizarCierrePorExpiracion(): void {
    this._sesionExpirando.set(false);
  }
}
