import { Directive, ElementRef, HostListener, inject, input } from '@angular/core';
import { NgControl } from '@angular/forms';
import type { TipoDocumento } from '../models/logistica.models';

function aplicarSanitizacion(
  inputEl: HTMLInputElement,
  ngControl: NgControl | null,
  sanitizado: string,
): void {
  if (inputEl.value !== sanitizado) {
    inputEl.value = sanitizado;
    ngControl?.control?.setValue(sanitizado, { emitEvent: true });
  }
}

/**
 * Permite únicamente letras (incluyendo tildes y ñ/Ñ). Sin espacios, números ni símbolos.
 */
@Directive({
  selector: '[appSoloLetras]',
  standalone: true,
})
export class SoloLetrasDirective {
  private readonly el = inject<ElementRef<HTMLInputElement>>(ElementRef);
  private readonly ngControl = inject(NgControl, { optional: true });

  @HostListener('input')
  onInput(): void {
    const limpio = this.el.nativeElement.value.replace(/[^A-Za-zÁÉÍÓÚáéíóúÑñÜü]/g, '');
    aplicarSanitizacion(this.el.nativeElement, this.ngControl, limpio);
  }
}

/**
 * Permite únicamente dígitos enteros (0-9). Sin letras, signos ni espacios.
 */
@Directive({
  selector: '[appSoloNumeros]',
  standalone: true,
})
export class SoloNumerosDirective {
  private readonly el = inject<ElementRef<HTMLInputElement>>(ElementRef);
  private readonly ngControl = inject(NgControl, { optional: true });

  @HostListener('input')
  onInput(): void {
    const limpio = this.el.nativeElement.value.replace(/\D/g, '');
    aplicarSanitizacion(this.el.nativeElement, this.ngControl, limpio);
  }
}

/**
 * Permite únicamente números decimales positivos con punto (ej. 0.4, 5.5).
 * Normaliza comas a punto y evita múltiples puntos decimales.
 */
@Directive({
  selector: '[appSoloDecimal]',
  standalone: true,
})
export class SoloDecimalDirective {
  private readonly el = inject<ElementRef<HTMLInputElement>>(ElementRef);
  private readonly ngControl = inject(NgControl, { optional: true });

  @HostListener('input')
  onInput(): void {
    let valor = this.el.nativeElement.value.replace(/,/g, '.').replace(/[^0-9.]/g, '');
    const partes = valor.split('.');
    if (partes.length > 2) {
      valor = `${partes[0]}.${partes.slice(1).join('')}`;
    }
    aplicarSanitizacion(this.el.nativeElement, this.ngControl, valor);
  }
}

/**
 * Permite únicamente caracteres válidos para dirección colombiana: alfanuméricos, espacios, '#' y '-'.
 */
@Directive({
  selector: '[appAlfanumericoDireccion]',
  standalone: true,
})
export class AlfanumericoDireccionDirective {
  private readonly el = inject<ElementRef<HTMLInputElement>>(ElementRef);
  private readonly ngControl = inject(NgControl, { optional: true });

  @HostListener('input')
  onInput(): void {
    const limpio = this.el.nativeElement.value.replace(/[^A-Za-zÁÉÍÓÚáéíóúÑñÜü0-9\s#-]/g, '');
    aplicarSanitizacion(this.el.nativeElement, this.ngControl, limpio);
  }
}

/**
 * Restringe caracteres del número de documento dinámicamente según el TipoDocumento seleccionado.
 */
@Directive({
  selector: '[appDocumentoSegunTipo]',
  standalone: true,
})
export class DocumentoSegunTipoDirective {
  readonly tipoDocumento = input.required<TipoDocumento>({ alias: 'appDocumentoSegunTipo' });

  private readonly el = inject<ElementRef<HTMLInputElement>>(ElementRef);
  private readonly ngControl = inject(NgControl, { optional: true });

  @HostListener('input')
  onInput(): void {
    const raw = this.el.nativeElement.value;
    const limpio =
      this.tipoDocumento() === 'Pasaporte'
        ? raw.replace(/[^A-Za-z0-9]/g, '').toUpperCase()
        : raw.replace(/\D/g, '');
    aplicarSanitizacion(this.el.nativeElement, this.ngControl, limpio);
  }
}
