import { environment } from '../../environments/environment';

const API = environment.apiUrl;

export const API_ENDPOINTS = {
  auth: {
    login: `${API}/auth/login`,
  },
  catalogos: {
    ciudades: `${API}/catalogos/ciudades`,
    configuracionTarifaria: `${API}/catalogos/configuracion-tarifaria`,
    actualizarParametro: (clave: string) =>
      `${API}/catalogos/parametros/${encodeURIComponent(clave)}`,
  },
  envios: {
    registrar: `${API}/envios`,
    porRemesa: (numeroRemesa: number) => `${API}/envios/${numeroRemesa}`,
  },
  reportes: {
    ventas: `${API}/reportes/ventas`,
  },
} as const;
