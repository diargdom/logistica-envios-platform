# Frontend — Aplicación Angular 22 (Standalone, Signals & Hooks HTTP)

Aplicación web desarrollada en **Angular 22** con **Standalone Components por defecto**, inyección idiomática con `inject()`, reactividad basada en **Signals (`signal()`, `computed()`, `effect()`)**, seguridad **JWT Bearer** (Functional Guard + Functional Interceptor) y **Tailwind CSS 3**.

## Estructura Modular del Proyecto

```text
frontend/src/
├── assets/images/
├── environments/
│   ├── environment.interface.ts             # Contrato tipado AppEnvironment
│   ├── environment.ts                       # Configuración desarrollo (http://localhost:5155/api)
│   └── environment.prod.ts                  # Configuración producción (/api vía fileReplacements)
└── app/
    ├── api/
    │   ├── endpoints.ts                     # Rutas centralizadas de la API
    │   ├── http.interceptor.ts              # HttpInterceptorFn: Bearer JWT, manejo 401 y errores globales RFC 7807
    │   └── http/
    │       ├── http-hook.types.ts
    │       ├── http-response.handler.ts     # Normalizador de ProblemDetails (RFC 7807)
    │       └── hooks/
    │           ├── use-get.ts               # Hook GET con Signal getting + DestroyRef
    │           ├── use-get-multiple.ts      # Hook forkJoin paralelo (ciudades + tarifas)
    │           └── use-http-mutation.ts     # Hook POST / PUT / PATCH / DELETE con Signal sending
    ├── components/
    │   ├── layout/main-layout/              # Shell principal, navegación y banner de notificaciones
    │   └── ui/
    │       ├── login-form/                  # Formulario de autenticación
    │       ├── envio-form/                  # Formulario 4 casillas + pre-cálculo reactivo con Signals
    │       ├── documento-remesa/            # Formato imprimible oficial de Guía/Remesa (@media print)
    │       └── documento-factura/           # Formato imprimible oficial de Factura a nombre del remitente
    ├── pages/
    │   ├── login/                           # Vista de Login
    │   ├── envios/                          # Admisión, confirmación con Remesa 1000001+ e impresión
    │   ├── reportes/                        # Grid de Reporte de Ventas (HU-05) con reimpresión
    │   └── pages.routes.ts                  # Rutas protegidas con authGuard (CanActivateFn)
    ├── services/
    │   └── liquidacion.service.ts           # Motor puro de pre-cálculo sin constantes quemadas
    ├── state/
    │   ├── auth.state.ts                    # Signals + effect() de sincronización de sesión
    │   ├── catalogos.state.ts               # Signals de 32 capitales y tarifas vigentes en BD
    │   └── notificacion.state.ts            # Estado global de alertas/errores
    ├── guards/
    │   └── auth.guard.ts                    # Functional Route Guards (authGuard / guestGuard)
    └── utils/
        ├── directives/                      # Control estricto de inputs en tiempo real (teclado y pegado)
        ├── models/                          # Contratos e interfaces de dominio
        └── validators/                      # Validaciones reactivas alineadas 1:1 con el backend .NET
```

## Patrones Clave Implementados

* **Centralización HTTP por Hooks:** Todas las llamadas al backend pasan por `useGet()`, `useGetMultiple()` y `useHttpMutation()`, gestionando estados de carga con `signal()` y limpieza automática con `takeUntilDestroyed(DestroyRef)`.
* **Signals (`signal`, `computed`, `effect`):**
  * `signal()` para sesión, catálogos, entradas del paquete, remesa confirmada y listado del Grid.
  * `computed()` para liquidación en tiempo real (volumen, valor bruto, recargo, subtotal, IVA y total) alimentada 100% desde `GET /api/catalogos/configuracion-tarifaria`.
  * `effect()` para sincronizar sesión en `sessionStorage` (`AuthState`) y sanitizar/revalidar `numeroDocumento` dinámicamente al cambiar `tipoDocumento` (`EnvioFormComponent`).
* **Control estricto de inputs:** Directivas `appSoloLetras` (tildes y `ñ`), `appSoloNumeros`, `appSoloDecimal`, `appAlfanumericoDireccion` (`#` y `-`) y `appDocumentoSegunTipo`, bloqueando caracteres inválidos tanto al digitar como al pegar (`paste`).
* **Seguridad JWT:** `authHttpInterceptor` adjunta `Authorization: Bearer <token>`, limpia la sesión y redirige a `/login` ante respuestas `HTTP 401`, y publica errores controlados (`422`, `500`) en el banner global.

## Ejecución Local (o en la máquina de la empresa)

1. Verifica que el backend `.NET 10` esté corriendo en `http://localhost:5155` (o ajusta `src/environments/environment.ts`).
2. Instala dependencias y levanta el servidor:
   ```powershell
   cd frontend
   npm install
   npm start
   ```
3. Abre `http://localhost:4200` e inicia sesión con `operador.logistico` / `Inter2026*`.
4. Ejecutar pruebas unitarias (`Vitest`) y compilación de producción:
   ```powershell
   npm test -- --watch=false
   npm run build
   ```
