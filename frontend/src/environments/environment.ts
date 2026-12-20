import type { AppEnvironment } from './environment.interface';

export const environment: AppEnvironment = {
  production: false,
  apiUrl: 'http://localhost:5155/api',
  appName: 'Inter Rapidísimo',
  authStorageKey: 'interrapidisimo_auth_session',
};
