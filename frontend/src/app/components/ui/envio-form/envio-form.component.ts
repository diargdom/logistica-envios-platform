import { CommonModule, CurrencyPipe, DecimalPipe } from '@angular/common';
import {
  Component,
  computed,
  DestroyRef,
  effect,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { LiquidacionService } from '../../../services/liquidacion.service';
import {
  AlfanumericoDireccionDirective,
  DocumentoSegunTipoDirective,
  SoloDecimalDirective,
  SoloLetrasDirective,
  SoloNumerosDirective,
} from '../../../utils/directives/input-control.directives';
import type {
  Ciudad,
  ConfiguracionTarifaria,
  RegistrarEnvioRequest,
  TipoDocumento,
} from '../../../utils/models/logistica.models';
import {
  documentoPorTipoValidator,
  mayorQueCeroValidator,
  REGEX_DIRECCION,
  REGEX_SOLO_LETRAS,
  REGEX_TELEFONO,
} from '../../../utils/validators/logistica.validators';

@Component({
  selector: 'app-envio-form',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    CurrencyPipe,
    DecimalPipe,
    SoloLetrasDirective,
    SoloNumerosDirective,
    SoloDecimalDirective,
    AlfanumericoDireccionDirective,
    DocumentoSegunTipoDirective,
  ],
  templateUrl: './envio-form.component.html',
})
export class EnvioFormComponent {
  readonly ciudades = input.required<Ciudad[]>();
  readonly configuracion = input<ConfiguracionTarifaria | null>(null);
  readonly enviando = input<boolean>(false);
  readonly refrescandoTarifas = input<boolean>(false);

  readonly registrar = output<RegistrarEnvioRequest>();
  readonly refrescarTarifas = output<void>();

  private readonly fb = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);
  private readonly liquidacionService = inject(LiquidacionService);

  readonly tiposDocumento: readonly TipoDocumento[] = ['CC', 'CE', 'NIT', 'Pasaporte'];

  // Signals reactivos para tipo de documento y datos del paquete
  readonly tipoDocRemitente = signal<TipoDocumento>('CC');
  readonly tipoDocDestinatario = signal<TipoDocumento>('CC');

  private readonly largoM = signal<number>(0);
  private readonly anchoM = signal<number>(0);
  private readonly altoM = signal<number>(0);
  private readonly pesoKg = signal<number>(0);
  private readonly valorDeclarado = signal<number>(0);

  readonly form = this.fb.nonNullable.group({
    remitente: this.fb.nonNullable.group({
      tipoDocumento: ['CC' as TipoDocumento, [Validators.required]],
      numeroDocumento: [
        '',
        [Validators.required, documentoPorTipoValidator(() => this.tipoDocRemitente())],
      ],
      primerNombre: ['', [Validators.required, Validators.pattern(REGEX_SOLO_LETRAS)]],
      segundoNombre: ['', [Validators.pattern(REGEX_SOLO_LETRAS)]],
      primerApellido: ['', [Validators.required, Validators.pattern(REGEX_SOLO_LETRAS)]],
      segundoApellido: ['', [Validators.pattern(REGEX_SOLO_LETRAS)]],
      ciudadId: [0, [Validators.required, Validators.min(1)]],
      direccion: ['', [Validators.required, Validators.pattern(REGEX_DIRECCION)]],
      telefono: ['', [Validators.required, Validators.pattern(REGEX_TELEFONO)]],
    }),
    destinatario: this.fb.nonNullable.group({
      tipoDocumento: ['CC' as TipoDocumento, [Validators.required]],
      numeroDocumento: [
        '',
        [Validators.required, documentoPorTipoValidator(() => this.tipoDocDestinatario())],
      ],
      primerNombre: ['', [Validators.required, Validators.pattern(REGEX_SOLO_LETRAS)]],
      segundoNombre: ['', [Validators.pattern(REGEX_SOLO_LETRAS)]],
      primerApellido: ['', [Validators.required, Validators.pattern(REGEX_SOLO_LETRAS)]],
      segundoApellido: ['', [Validators.pattern(REGEX_SOLO_LETRAS)]],
      ciudadId: [0, [Validators.required, Validators.min(1)]],
      direccion: ['', [Validators.required, Validators.pattern(REGEX_DIRECCION)]],
      telefono: ['', [Validators.required, Validators.pattern(REGEX_TELEFONO)]],
    }),
    paquete: this.fb.nonNullable.group({
      largoM: ['', [Validators.required, mayorQueCeroValidator()]],
      anchoM: ['', [Validators.required, mayorQueCeroValidator()]],
      altoM: ['', [Validators.required, mayorQueCeroValidator()]],
      pesoKg: ['', [Validators.required, mayorQueCeroValidator()]],
      valorDeclarado: ['', [Validators.required, mayorQueCeroValidator()]],
    }),
  });

  // Pre-cálculo reactivo 100% con computed() alimentado desde parámetros de BD
  readonly precalculo = computed(() =>
    this.liquidacionService.calcularPreliquidacion(
      this.largoM(),
      this.anchoM(),
      this.altoM(),
      this.pesoKg(),
      this.valorDeclarado(),
      this.configuracion(),
    ),
  );

  readonly ventaBloqueada = computed(
    () => this.precalculo().excedeVolumen || this.precalculo().excedeValorDeclarado,
  );

  constructor() {
    this.form.controls.remitente.controls.tipoDocumento.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((tipo) => this.tipoDocRemitente.set(tipo));

    this.form.controls.destinatario.controls.tipoDocumento.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((tipo) => this.tipoDocDestinatario.set(tipo));

    this.form.controls.paquete.valueChanges
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe((val) => {
        this.largoM.set(Number(val.largoM) || 0);
        this.anchoM.set(Number(val.anchoM) || 0);
        this.altoM.set(Number(val.altoM) || 0);
        this.pesoKg.set(Number(val.pesoKg) || 0);
        this.valorDeclarado.set(Number(val.valorDeclarado) || 0);
      });

    // Uso idiomático de effect(): al cambiar el tipo de documento, sanitiza y revalida el número
    effect(() => {
      const tipoRem = this.tipoDocRemitente();
      const ctrl = this.form.controls.remitente.controls.numeroDocumento;
      const actual = ctrl.value;
      const sanitizado =
        tipoRem === 'Pasaporte'
          ? actual.replace(/[^A-Za-z0-9]/g, '').toUpperCase()
          : actual.replace(/\D/g, '');
      if (sanitizado !== actual) {
        ctrl.setValue(sanitizado, { emitEvent: false });
      }
      ctrl.updateValueAndValidity({ emitEvent: false });
    });

    effect(() => {
      const tipoDest = this.tipoDocDestinatario();
      const ctrl = this.form.controls.destinatario.controls.numeroDocumento;
      const actual = ctrl.value;
      const sanitizado =
        tipoDest === 'Pasaporte'
          ? actual.replace(/[^A-Za-z0-9]/g, '').toUpperCase()
          : actual.replace(/\D/g, '');
      if (sanitizado !== actual) {
        ctrl.setValue(sanitizado, { emitEvent: false });
      }
      ctrl.updateValueAndValidity({ emitEvent: false });
    });
  }

  onSubmit(): void {
    if (this.form.invalid || this.ventaBloqueada() || !this.precalculo().esValidoParaLiquidar) {
      this.form.markAllAsTouched();
      return;
    }

    const raw = this.form.getRawValue();
    this.registrar.emit({
      remitente: {
        tipoDocumento: raw.remitente.tipoDocumento,
        numeroDocumento: raw.remitente.numeroDocumento.trim(),
        primerNombre: raw.remitente.primerNombre.trim(),
        segundoNombre: raw.remitente.segundoNombre.trim() || null,
        primerApellido: raw.remitente.primerApellido.trim(),
        segundoApellido: raw.remitente.segundoApellido.trim() || null,
        ciudadId: Number(raw.remitente.ciudadId),
        direccion: raw.remitente.direccion.trim(),
        telefono: raw.remitente.telefono.trim(),
      },
      destinatario: {
        tipoDocumento: raw.destinatario.tipoDocumento,
        numeroDocumento: raw.destinatario.numeroDocumento.trim(),
        primerNombre: raw.destinatario.primerNombre.trim(),
        segundoNombre: raw.destinatario.segundoNombre.trim() || null,
        primerApellido: raw.destinatario.primerApellido.trim(),
        segundoApellido: raw.destinatario.segundoApellido.trim() || null,
        ciudadId: Number(raw.destinatario.ciudadId),
        direccion: raw.destinatario.direccion.trim(),
        telefono: raw.destinatario.telefono.trim(),
      },
      largoM: Number(raw.paquete.largoM),
      anchoM: Number(raw.paquete.anchoM),
      altoM: Number(raw.paquete.altoM),
      pesoKg: Number(raw.paquete.pesoKg),
      valorDeclarado: Number(raw.paquete.valorDeclarado),
    });
  }

  limpiarFormulario(): void {
    this.form.reset({
      remitente: {
        tipoDocumento: 'CC',
        numeroDocumento: '',
        primerNombre: '',
        segundoNombre: '',
        primerApellido: '',
        segundoApellido: '',
        ciudadId: 0,
        direccion: '',
        telefono: '',
      },
      destinatario: {
        tipoDocumento: 'CC',
        numeroDocumento: '',
        primerNombre: '',
        segundoNombre: '',
        primerApellido: '',
        segundoApellido: '',
        ciudadId: 0,
        direccion: '',
        telefono: '',
      },
      paquete: {
        largoM: '',
        anchoM: '',
        altoM: '',
        pesoKg: '',
        valorDeclarado: '',
      },
    });
  }
}
