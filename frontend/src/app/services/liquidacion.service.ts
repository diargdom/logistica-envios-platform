import { Injectable } from '@angular/core';
import type {
  ConfiguracionTarifaria,
  PrecalculoLiquidacion,
} from '../utils/models/logistica.models';

function redondear(valor: number, decimales: number): number {
  const factor = Math.pow(10, decimales);
  return Math.round((valor + Number.EPSILON) * factor) / factor;
}

@Injectable({ providedIn: 'root' })
export class LiquidacionService {
  calcularPreliquidacion(
    largoM: number,
    anchoM: number,
    altoM: number,
    pesoKg: number,
    valorDeclarado: number,
    config: ConfiguracionTarifaria | null,
  ): PrecalculoLiquidacion {
    const volumenExacto =
      largoM > 0 && anchoM > 0 && altoM > 0 ? largoM * anchoM * altoM : 0;
    const volumenM3 = redondear(volumenExacto, 4);

    if (!config) {
      return {
        volumenM3,
        excedeVolumen: false,
        excedeValorDeclarado: false,
        esValidoParaLiquidar: false,
        valorBruto: 0,
        porcentajeValorDeclarado: 0,
        cargoValorDeclarado: 0,
        subtotal: 0,
        porcentajeIva: 0,
        valorIva: 0,
        totalPagar: 0,
        mensajeBloqueo: null,
      };
    }

    const excedeVolumen = volumenExacto > config.limiteVolumetricoM3;
    const excedeValorDeclarado = valorDeclarado > config.valorDeclaradoMaximo;

    let mensajeBloqueo: string | null = null;
    if (excedeVolumen) {
      mensajeBloqueo = `VENTA BLOQUEADA: El volumen (${volumenM3.toFixed(3)} m³) supera el límite permitido (${config.limiteVolumetricoM3} m³).`;
    } else if (excedeValorDeclarado) {
      mensajeBloqueo = `VENTA BLOQUEADA: El valor declarado ($${valorDeclarado.toLocaleString('es-CO')}) supera el tope máximo ($${config.valorDeclaradoMaximo.toLocaleString('es-CO')}).`;
    }

    if (
      excedeVolumen ||
      excedeValorDeclarado ||
      volumenExacto <= 0 ||
      pesoKg <= 0 ||
      valorDeclarado <= 0
    ) {
      return {
        volumenM3,
        excedeVolumen,
        excedeValorDeclarado,
        esValidoParaLiquidar: false,
        valorBruto: 0,
        porcentajeValorDeclarado: 0,
        cargoValorDeclarado: 0,
        subtotal: 0,
        porcentajeIva: config.porcentajeIva,
        valorIva: 0,
        totalPagar: 0,
        mensajeBloqueo,
      };
    }

    const pesoExcedente = pesoKg > config.pesoBaseKg ? pesoKg - config.pesoBaseKg : 0;
    const valorBruto = redondear(
      config.tarifaBase + pesoExcedente * config.valorKgAdicional,
      2,
    );

    const rango = config.rangosValorDeclarado.find(
      (r) =>
        valorDeclarado > r.valorMinimoExclusivo &&
        valorDeclarado <= r.valorMaximoInclusivo,
    );

    const porcentajeValorDeclarado = rango?.porcentajeRecargo ?? 0;
    const cargoValorDeclarado = redondear(
      valorBruto * (porcentajeValorDeclarado / 100),
      2,
    );
    const subtotal = redondear(valorBruto + cargoValorDeclarado, 2);
    const valorIva = redondear(subtotal * (config.porcentajeIva / 100), 2);
    const totalPagar = redondear(subtotal + valorIva, 2);

    return {
      volumenM3,
      excedeVolumen: false,
      excedeValorDeclarado: false,
      esValidoParaLiquidar: rango !== undefined,
      valorBruto,
      porcentajeValorDeclarado,
      cargoValorDeclarado,
      subtotal,
      porcentajeIva: config.porcentajeIva,
      valorIva,
      totalPagar,
      mensajeBloqueo:
        rango === undefined
          ? 'No existe un rango de valor declarado configurado en base de datos para este monto.'
          : null,
    };
  }
}
