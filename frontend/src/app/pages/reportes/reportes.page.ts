import { CommonModule, CurrencyPipe, DatePipe, DecimalPipe } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { API_ENDPOINTS } from '../../api/endpoints';
import { useGet } from '../../api/http';
import { DocumentoFacturaComponent } from '../../components/ui/documento-factura/documento-factura.component';
import { DocumentoRemesaComponent } from '../../components/ui/documento-remesa/documento-remesa.component';
import { NotificacionState } from '../../state/notificacion.state';
import type { EnvioDetalle, ReporteVentaItem } from '../../utils/models/logistica.models';

@Component({
  selector: 'app-reportes-page',
  standalone: true,
  imports: [
    CommonModule,
    CurrencyPipe,
    DatePipe,
    DecimalPipe,
    DocumentoRemesaComponent,
    DocumentoFacturaComponent,
  ],
  templateUrl: './reportes.page.html',
})
export class ReportesPageComponent implements OnInit {
  private readonly notificacionState = inject(NotificacionState);
  private readonly reporteHook = useGet();
  private readonly detalleHook = useGet();

  readonly cargando = this.reporteHook.getting;
  readonly cargandoDetalle = this.detalleHook.getting;

  readonly ventas = signal<ReporteVentaItem[]>([]);
  readonly filtro = signal<string>('');
  readonly envioSeleccionado = signal<EnvioDetalle | null>(null);
  readonly documentoActivo = signal<'remesa' | 'factura' | null>(null);

  readonly ventasFiltradas = computed(() => {
    const termino = this.filtro().trim().toLowerCase();
    if (!termino) return this.ventas();
    return this.ventas().filter(
      (v) =>
        String(v.numeroRemesa).includes(termino) ||
        v.origenCiudad.toLowerCase().includes(termino) ||
        v.destinoCiudad.toLowerCase().includes(termino) ||
        v.origenDireccion.toLowerCase().includes(termino) ||
        v.destinoDireccion.toLowerCase().includes(termino),
    );
  });

  ngOnInit(): void {
    this.cargarVentas();
  }

  cargarVentas(): void {
    this.reporteHook.getInfo<ReporteVentaItem[]>(
      API_ENDPOINTS.reportes.ventas,
      (lista) => this.ventas.set(lista ?? []),
      (err) => {
        if (err.statusCode === 401) return;
        this.notificacionState.mostrarError('Error al consultar reporte de ventas', err.message);
      },
    );
  }

  actualizarFiltro(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.filtro.set(input.value);
  }

  abrirDocumentoDeVenta(numeroRemesa: number, tipo: 'remesa' | 'factura'): void {
    this.detalleHook.getInfo<EnvioDetalle>(
      API_ENDPOINTS.envios.porRemesa(numeroRemesa),
      (detalle) => {
        this.envioSeleccionado.set(detalle);
        this.documentoActivo.set(tipo);
      },
      (err) => {
        if (err.statusCode === 401) return;
        this.notificacionState.mostrarError(
          `No fue posible cargar la remesa ${numeroRemesa}`,
          err.message,
        );
      },
    );
  }

  cerrarDocumento(): void {
    this.documentoActivo.set(null);
    this.envioSeleccionado.set(null);
  }
}
