import { describe, expect, it } from 'vitest';
import type { ConfiguracionTarifaria } from '../utils/models/logistica.models';
import { LiquidacionService } from './liquidacion.service';

const CONFIG_ESTANDAR: ConfiguracionTarifaria = {
  tarifaBase: 45000,
  pesoBaseKg: 5,
  valorKgAdicional: 2000,
  valorDeclaradoMaximo: 1500000,
  limiteVolumetricoM3: 1.2,
  porcentajeIva: 19,
  rangosValorDeclarado: [
    { codigo: 'RANGO_VD_1', valorMinimoExclusivo: 0, valorMaximoInclusivo: 100000, porcentajeRecargo: 1.0, descripcion: 'Hasta $100.000' },
    { codigo: 'RANGO_VD_2', valorMinimoExclusivo: 100000, valorMaximoInclusivo: 500000, porcentajeRecargo: 1.5, descripcion: 'Hasta $500.000' },
    { codigo: 'RANGO_VD_3', valorMinimoExclusivo: 500000, valorMaximoInclusivo: 750000, porcentajeRecargo: 2.5, descripcion: 'Hasta $750.000' },
    { codigo: 'RANGO_VD_4', valorMinimoExclusivo: 750000, valorMaximoInclusivo: 1000000, porcentajeRecargo: 3.0, descripcion: 'Hasta $1.000.000' },
    { codigo: 'RANGO_VD_5', valorMinimoExclusivo: 1000000, valorMaximoInclusivo: 1500000, porcentajeRecargo: 4.0, descripcion: 'Hasta $1.500.000' },
  ],
};

describe('LiquidacionService (Pre-cálculo reactivo)', () => {
  const service = new LiquidacionService();

  it('debe coincidir exactamente con el Ejemplo 1 (Estándar - 1.0%)', () => {
    const res = service.calcularPreliquidacion(0.4, 0.3, 0.2, 4, 80000, CONFIG_ESTANDAR);
    expect(res.volumenM3).toBe(0.024);
    expect(res.valorBruto).toBe(45000);
    expect(res.cargoValorDeclarado).toBe(450);
    expect(res.subtotal).toBe(45450);
    expect(res.valorIva).toBe(8635.5);
    expect(res.totalPagar).toBe(54085.5);
  });

  it('debe coincidir exactamente con el Ejemplo 2 (Intermedio - 2.5%)', () => {
    const res = service.calcularPreliquidacion(0.5, 0.5, 0.4, 8, 600000, CONFIG_ESTANDAR);
    expect(res.volumenM3).toBe(0.1);
    expect(res.valorBruto).toBe(51000);
    expect(res.cargoValorDeclarado).toBe(1275);
    expect(res.subtotal).toBe(52275);
    expect(res.valorIva).toBe(9932.25);
    expect(res.totalPagar).toBe(62207.25);
  });

  it('debe coincidir exactamente con el Ejemplo 3 (Pesado - 4.0%)', () => {
    const res = service.calcularPreliquidacion(1.0, 1.0, 1.0, 15, 1200000, CONFIG_ESTANDAR);
    expect(res.volumenM3).toBe(1.0);
    expect(res.valorBruto).toBe(65000);
    expect(res.cargoValorDeclarado).toBe(2600);
    expect(res.subtotal).toBe(67600);
    expect(res.valorIva).toBe(12844);
    expect(res.totalPagar).toBe(80444);
  });

  it('debe bloquear la venta si el volumen excede 1.2 m³ o valor declarado excede $1.500.000', () => {
    const vol = service.calcularPreliquidacion(1.5, 1.0, 0.9, 4, 80000, CONFIG_ESTANDAR);
    expect(vol.excedeVolumen).toBe(true);
    expect(vol.esValidoParaLiquidar).toBe(false);

    const vd = service.calcularPreliquidacion(0.5, 0.5, 0.5, 4, 1500001, CONFIG_ESTANDAR);
    expect(vd.excedeValorDeclarado).toBe(true);
    expect(vd.esValidoParaLiquidar).toBe(false);
  });
});
