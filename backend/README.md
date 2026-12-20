# Backend — API REST Cadena de Valor Logística (.NET 10 / Hexagonal)

API REST desarrollada en **`.NET 10`** bajo **Arquitectura Hexagonal (Puertos y Adaptadores)** con desacoplamiento estricto entre capas, persistencia híbrida (**EF Core 10** para comandos/seeding + **Dapper** para el Grid de reportes), seguridad **JWT Bearer** y manejo global de excepciones conforme a **RFC 7807 (`IExceptionHandler` + `ProblemDetails`)**.

## Arquitectura de Capas

```text
backend/
├── Directory.Build.props                       # Configuración global net10.0, Nullable, Analyzers
├── global.json                                 # Fija SDK mínimo .NET 10 (rollForward: latestMajor)
├── InterRapidisimo.Logistica.sln
├── src/
│   ├── InterRapidisimo.Logistica.Dominio/      # 0 paquetes externos. Entidades, Value Objects, Excepciones y LiquidacionEnvioService
│   ├── InterRapidisimo.Logistica.Aplicacion/   # Casos de uso, Puertos In/Out, DTOs y FluentValidation
│   ├── InterRapidisimo.Logistica.Infraestructura/ # EF Core 10, Dapper (Grid), DataSeeder solo-inserción, BCrypt y JWT
│   └── InterRapidisimo.Logistica.Api/          # Controllers, GlobalExceptionHandler (IExceptionHandler), Swagger Bearer, DI
└── tests/
    └── InterRapidisimo.Logistica.Test/         # Pruebas unitarias xUnit (Dominio y Validadores de Aplicación)
```

## Decisiones Técnicas Clave

1. **Pureza Hexagonal:** `Dominio` no tiene referencias a EF Core, Dapper ni ASP.NET Core. Toda la lógica tarifaria reside en `LiquidacionEnvioService` y los Value Objects (`DimensionesPaquete`, `DocumentoIdentidad`, `PersonaEnvio`).
2. **EF Core + Dapper (CQRS pragmático):**
   * **EF Core 10** gestiona el registro transaccional de envíos (recuperando automáticamente `NumeroRemesa` desde `dbo.SeqNumeroRemesa` a partir de `1000001`), consultas de catálogos (`AsNoTracking`) y el `LogisticaDataSeeder`.
   * **Dapper** atiende `GET /api/reportes/ventas` (`ReporteVentasDapperRepository`) proyectando directamente desde `dbo.Envios` ordenado por `FechaRegistroUtc DESC`.
3. **Parametrización en vivo sin caché stale e idempotencia solo-inserción:**
   * `LogisticaDataSeeder` ejecuta únicamente inserciones validando por clave natural (`NombreUsuario`, `Clave`, `Codigo`, `CodigoDane`). Nunca sobrescribe registros existentes.
   * `ConfiguracionTarifariaRepository` lee directamente de BD (`AsNoTracking`), por lo que cualquier `UPDATE` en vivo sobre tarifas o rangos se refleja de inmediato sin recompilar ni reiniciar.
4. **Cero Confianza en el Cliente:** `POST /api/envios` no recibe totales ni impuestos del cliente; recalcula en `Dominio` con las tarifas vigentes de BD y guarda el snapshot histórico para reimpresiones fieles.
5. **Códigos HTTP Semánticos (`IExceptionHandler` + `ProblemDetails` RFC 7807):**
   * `400 Bad Request`: errores de contrato/formato (`FluentValidation`).
   * `401 Unauthorized`: credenciales inválidas o token JWT ausente/inválido/expirado.
   * `403 Forbidden`: sin permisos suficientes.
   * `404 Not Found`: remesa inexistente.
   * `422 Unprocessable Entity`: violación de reglas de negocio (`VOLUMEN_EXCEDIDO`, `VALOR_DECLARADO_EXCEDIDO`, etc.).
   * `500 Internal Server Error`: errores no controlados sin filtrar detalles internos.

## Endpoints Principales

| Método | Ruta | Auth | Descripción |
| :--- | :--- | :---: | :--- |
| `GET` | `/api/health` | Pública | Verificación de estado del servicio |
| `POST` | `/api/auth/login` | Pública | Autenticación contra usuario sembrado (BCrypt) y emisión de JWT |
| `GET` | `/api/catalogos/ciudades` | Bearer JWT | Catálogo de 32 ciudades capitales de Colombia |
| `GET` | `/api/catalogos/configuracion-tarifaria` | Bearer JWT | Parámetros tarifarios, límites, IVA y rangos vigentes en BD |
| `PATCH` | `/api/catalogos/parametros/{clave}` | Bearer JWT | Actualización parcial en vivo de un parámetro de negocio en BD (`.NET 10`) |
| `POST` | `/api/envios` | Bearer JWT | Registra venta, liquida en Dominio y retorna `NumeroRemesa` (`1000001+`) |
| `GET` | `/api/envios/{numeroRemesa}` | Bearer JWT | Detalle completo para impresión/reimpresión de Guía y Factura |
| `GET` | `/api/reportes/ventas` | Bearer JWT | Grid tabular de ventas consultado con Dapper |

## Ejecución Local (o en la máquina de la empresa)

1. Ajustar `ConnectionStrings:DefaultConnection` en `src/InterRapidisimo.Logistica.Api/appsettings.json` si tu instancia de SQL Server difiere de `.\SQLEXPRESS`.
2. Asegurar la BD instalada (ver `../database/README.md`).
3. Ejecutar pruebas unitarias:
   ```powershell
   cd backend
   dotnet test InterRapidisimo.Logistica.sln
   ```
4. Ejecutar la API:
   ```powershell
   dotnet run --project src/InterRapidisimo.Logistica.Api
   ```
5. Abrir Swagger UI en `http://localhost:5155/swagger` (o `https://localhost:7155/swagger`), autenticarse en `POST /api/auth/login` con `operador.logistico` / `Inter2026*` y pegar el token en el botón **Authorize**.
