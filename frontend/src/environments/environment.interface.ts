export interface AppEnvironment {
  readonly production: boolean;
  readonly apiUrl: string;
  readonly appName: string;
  readonly authStorageKey: string;
}
