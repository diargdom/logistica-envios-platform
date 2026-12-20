import { computed, Injectable, signal } from '@angular/core';
import type { Ciudad, ConfiguracionTarifaria } from '../utils/models/logistica.models';

@Injectable({ providedIn: 'root' })
export class CatalogosState {
  private readonly _ciudades = signal<Ciudad[]>([]);
  private readonly _configuracion = signal<ConfiguracionTarifaria | null>(null);

  readonly ciudades = this._ciudades.asReadonly();
  readonly configuracion = this._configuracion.asReadonly();
  readonly catalogosCargados = computed(
    () => this._ciudades().length > 0 && this._configuracion() !== null,
  );

  establecerCatalogos(ciudades: Ciudad[], configuracion: ConfiguracionTarifaria): void {
    this._ciudades.set(ciudades);
    this._configuracion.set(configuracion);
  }

  actualizarConfiguracion(configuracion: ConfiguracionTarifaria): void {
    this._configuracion.set(configuracion);
  }

  limpiar(): void {
    this._ciudades.set([]);
    this._configuracion.set(null);
  }
}
