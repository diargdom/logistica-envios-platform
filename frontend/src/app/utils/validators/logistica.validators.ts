import type { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';
import type { TipoDocumento } from '../models/logistica.models';

export const REGEX_SOLO_LETRAS = /^[A-Za-zÁÉÍÓÚáéíóúÑñÜü]+$/;
export const REGEX_DIRECCION = /^[A-Za-zÁÉÍÓÚáéíóúÑñÜü0-9\s#-]+$/;
export const REGEX_TELEFONO = /^\d{7,15}$/;

export function documentoPorTipoValidator(obtenerTipo: () => TipoDocumento): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const valor = String(control.value ?? '').trim();
    if (!valor) return null;

    const tipo = obtenerTipo();
    let valido = false;

    switch (tipo) {
      case 'CC':
      case 'CE':
        valido = /^\d{5,12}$/.test(valor);
        break;
      case 'NIT':
        valido = /^\d{8,12}$/.test(valor);
        break;
      case 'Pasaporte':
        valido = /^[A-Za-z0-9]{5,15}$/.test(valor);
        break;
    }

    return valido ? null : { documentoInvalido: { tipo } };
  };
}

export function mayorQueCeroValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const raw = String(control.value ?? '').trim();
    if (!raw) return null;
    const num = Number(raw);
    if (Number.isNaN(num) || num <= 0) {
      return { mayorQueCero: true };
    }
    return null;
  };
}
