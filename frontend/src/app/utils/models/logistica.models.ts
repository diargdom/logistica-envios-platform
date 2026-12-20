export type TipoDocumento = 'CC' | 'CE' | 'NIT' | 'Pasaporte';

export interface LoginRequest {
  nombreUsuario: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  expiraUtc: string;
  nombreUsuario: string;
  nombreCompleto: string;
  rol: string;
}

export interface Ciudad {
  id: number;
  codigoDane: string;
  nombre: string;
  departamento: string;
}

export interface RangoValorDeclarado {
  codigo: string;
  valorMinimoExclusivo: number;
  valorMaximoInclusivo: number;
  porcentajeRecargo: number;
  descripcion: string;
}

export interface ConfiguracionTarifaria {
  tarifaBase: number;
  pesoBaseKg: number;
  valorKgAdicional: number;
  valorDeclaradoMaximo: number;
  limiteVolumetricoM3: number;
  porcentajeIva: number;
  rangosValorDeclarado: RangoValorDeclarado[];
}

export interface PersonaEnvioRequest {
  tipoDocumento: TipoDocumento;
  numeroDocumento: string;
  primerNombre: string;
  segundoNombre: string | null;
  primerApellido: string;
  segundoApellido: string | null;
  ciudadId: number;
  direccion: string;
  telefono: string;
}

export interface RegistrarEnvioRequest {
  remitente: PersonaEnvioRequest;
  destinatario: PersonaEnvioRequest;
  largoM: number;
  anchoM: number;
  altoM: number;
  pesoKg: number;
  valorDeclarado: number;
}

export interface PersonaEnvioDetalle {
  tipoDocumento: string;
  numeroDocumento: string;
  primerNombre: string;
  segundoNombre: string | null;
  primerApellido: string;
  segundoApellido: string | null;
  nombreCompleto: string;
  ciudadId: number;
  ciudadNombre: string;
  direccion: string;
  telefono: string;
}

export interface EnvioDetalle {
  id: string;
  numeroRemesa: number;
  fechaRegistroUtc: string;
  usuarioRegistro: string;
  remitente: PersonaEnvioDetalle;
  destinatario: PersonaEnvioDetalle;
  largoM: number;
  anchoM: number;
  altoM: number;
  volumenM3: number;
  pesoKg: number;
  valorDeclarado: number;
  valorBruto: number;
  porcentajeValorDeclarado: number;
  cargoValorDeclarado: number;
  subtotal: number;
  porcentajeIva: number;
  valorIva: number;
  totalPagar: number;
}

export interface ReporteVentaItem {
  id: string;
  numeroRemesa: number;
  fechaRegistroUtc: string;
  origenCiudad: string;
  origenDireccion: string;
  destinoCiudad: string;
  destinoDireccion: string;
  pesoKg: number;
  valorDeclarado: number;
  totalPagar: number;
}

export interface PrecalculoLiquidacion {
  volumenM3: number;
  excedeVolumen: boolean;
  excedeValorDeclarado: boolean;
  esValidoParaLiquidar: boolean;
  valorBruto: number;
  porcentajeValorDeclarado: number;
  cargoValorDeclarado: number;
  subtotal: number;
  porcentajeIva: number;
  valorIva: number;
  totalPagar: number;
  mensajeBloqueo: string | null;
}
