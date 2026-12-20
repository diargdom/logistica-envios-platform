import { CommonModule, CurrencyPipe } from '@angular/common';
import { Component, inject, OnInit, signal, viewChild } from '@angular/core';
import { API_ENDPOINTS } from '../../api/endpoints';
import { useGet, useGetMultiple, useHttpMutation } from '../../api/http';
import { DocumentoFacturaComponent } from '../../components/ui/documento-factura/documento-factura.component';
import { DocumentoRemesaComponent } from '../../components/ui/documento-remesa/documento-remesa.component';
import { EnvioFormComponent } from '../../components/ui/envio-form/envio-form.component';
import { CatalogosState } from '../../state/catalogos.state';
import { NotificacionState } from '../../state/notificacion.state';
import type {
  Ciudad,
  ConfiguracionTarifaria,
  EnvioDetalle,
  RegistrarEnvioRequest,
} from '../../utils/models/logistica.models';

@Component({
  selector: 'app-envios-page',
  standalone: true,
  imports: [
    CommonModule,
    CurrencyPipe,
    EnvioFormComponent,
    DocumentoRemesaComponent,
    DocumentoFacturaComponent,
  ],
  templateUrl: './envios.page.html',
})
export class EnviosPageComponent implements OnInit {
  readonly catalogosState = inject(CatalogosState);
  private readonly notificacionState = inject(NotificacionState);

  private readonly catalogosHook = useGetMultiple();
  private readonly tarifasHook = useGet();
  private readonly registrarHook = useHttpMutation();

  readonly envioFormRef = viewChild(EnvioFormComponent);

  readonly cargandoCatalogos = this.catalogosHook.getting;
  readonly refrescandoTarifas = this.tarifasHook.getting;
  readonly registrando = this.registrarHook.sending;

  readonly envioConfirmado = signal<EnvioDetalle | null>(null);
  readonly documentoActivo = signal<'remesa' | 'factura' | null>(null);

  ngOnInit(): void {
    this.cargarCatalogosYTarifas();
  }

  cargarCatalogosYTarifas(): void {
    this.catalogosHook.getMultiple<[Ciudad[], ConfiguracionTarifaria]>(
      [API_ENDPOINTS.catalogos.ciudades, API_ENDPOINTS.catalogos.configuracionTarifaria],
      ([ciudades, configuracion]) => {
        this.catalogosState.establecerCatalogos(ciudades, configuracion);
      },
      (err) => {
        if (err.statusCode === 401) return;
        this.notificacionState.mostrarError('Error al cargar catálogos', err.message);
      },
    );
  }

  refrescarTarifasDesdeBd(): void {
    this.tarifasHook.getInfo<ConfiguracionTarifaria>(
      API_ENDPOINTS.catalogos.configuracionTarifaria,
      (configuracion) => {
        this.catalogosState.actualizarConfiguracion(configuracion);
        this.notificacionState.mostrarInfo(
          'Tarifas sincronizadas',
          'Se actualizaron las tarifas, porcentajes e IVA directamente desde la base de datos.',
        );
      },
      (err) => {
        if (err.statusCode === 401) return;
        this.notificacionState.mostrarError('Error al actualizar tarifas', err.message);
      },
    );
  }

  registrarEnvio(payload: RegistrarEnvioRequest): void {
    this.notificacionState.limpiar();

    this.registrarHook.sendRequest<EnvioDetalle>(
      API_ENDPOINTS.envios.registrar,
      'POST',
      (detalle) => {
        this.envioConfirmado.set(detalle);
        this.notificacionState.mostrarExito(
          'Venta registrada exitosamente',
          `Se generó el número de remesa ${detalle.numeroRemesa}.`,
        );
        this.envioFormRef()?.limpiarFormulario();
      },
      (err) => {
        if (err.statusCode === 401) return;
        this.notificacionState.mostrarError(
          err.title ?? 'No fue posible registrar el envío',
          err.message,
        );
      },
      payload,
    );
  }

  abrirDocumento(tipo: 'remesa' | 'factura'): void {
    this.documentoActivo.set(tipo);
  }

  cerrarDocumento(): void {
    this.documentoActivo.set(null);
  }

  nuevoEnvio(): void {
    this.envioConfirmado.set(null);
    this.documentoActivo.set(null);
    this.refrescarTarifasDesdeBd();
  }
}
