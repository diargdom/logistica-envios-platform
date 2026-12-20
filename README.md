# Inter Rapidísimo — Plataforma Logística Full Stack (.NET 10 + Angular 22 + JWT)

Solución desarrollada por **Diego Alejandro Argumedo** para la evaluación técnica de **Líder Técnico Full Stack** (Cadena de Valor Logística: Admisión, Liquidación, Facturación y Consulta de Envíos + Evaluación Complementaria AWS & Azure DevOps).

---

## 1. Estructura del Repositorio

```text
PruebaTecnicaLT/
├── database/                    # Diagrama ER, scripts SQL idempotentes (01..03) e instalador PowerShell
├── backend/                     # .NET 10 API REST (Arquitectura Hexagonal: Dominio, Aplicacion, Infraestructura, Api, Test)
├── frontend/                    # Angular 22 (Standalone Components, Signals, HTTP Hooks, JWT, Tailwind CSS)
├── arquitectura-aws-devops/     # Anexo 2: Diagrama único AWS, ADR estilo CTC y Hoja de Ruta SDLC en Azure DevOps
└── docker-compose.yml           # Opcional: SQL Server 2022 Express en Docker
```

Documentación detallada por módulo:
* Base de datos y Diagrama ER: [database/README.md](./database/README.md) · [database/diagrama-er.md](./database/diagrama-er.md)
* Backend `.NET 10`: [backend/README.md](./backend/README.md)
* Frontend `Angular 22`: [frontend/README.md](./frontend/README.md)
* Anexo 2 (AWS + Azure DevOps): [arquitectura-aws-devops/README.md](./arquitectura-aws-devops/README.md)

---

## 2. Credenciales del Usuario de Prueba (Data Seeding Idempotente)

El sistema aprovisiona automáticamente el usuario inicial mediante **Data Seeding idempotente solo-inserción** (tanto en `03_seed_idempotente.sql` como en `LogisticaDataSeeder` al iniciar la API), almacenando la contraseña cifrada con **BCrypt** (cost 11):

| Campo | Valor |
| :--- | :--- |
| **Usuario** | `operador.logistico` |
| **Contraseña** | `Inter2026*` |
| **Rol** | `OperadorLogistico` |

---

## 3. Instrucciones de Despliegue y Ejecución

### Prerrequisitos
* **SQL Server** (2019/2022 Express, LocalDB o Docker con `docker-compose.yml`).
* **`.NET 10 SDK`** (o superior compatible, ver `backend/global.json`).
* **`Node.js 22+`** y **`npm`**.

### Paso 1 — Base de Datos (Scripts SQL Idempotentes)

**Opción A (PowerShell — sin requerir `sqlcmd`, ideal en cualquier PC):**
```powershell
# Reemplace ".\SQLEXPRESS" por su instancia local (ej. "(localdb)\MSSQLLocalDB" o "localhost")
powershell -ExecutionPolicy Bypass -File .\database\scripts\instalar_bd.ps1 -ServerInstance ".\SQLEXPRESS"
```

**Opción B (Docker SQL Server opcional):**
```powershell
docker compose up -d
powershell -ExecutionPolicy Bypass -File .\database\scripts\instalar_bd.ps1 -ServerInstance "localhost,1433" -Username "sa" -Password "YourStrong!Passw0rd2026"
```

**Opción C (SSMS):** Ejecutar en orden los archivos de `database/scripts/`: `01_crear_base_de_datos.sql`, `02_crear_esquema_y_secuencia.sql` y `03_seed_idempotente.sql`.

*(Si su instancia SQL Server difiere de `.\SQLEXPRESS`, actualice `ConnectionStrings:DefaultConnection` en `backend/src/InterRapidisimo.Logistica.Api/appsettings.json`).*

### Paso 2 — Backend (`.NET 10` API REST + Swagger Bearer)

```powershell
cd backend
dotnet build InterRapidisimo.Logistica.sln
dotnet run --project src/InterRapidisimo.Logistica.Api
```
* API disponible en `http://localhost:5155` (HTTPS en `https://localhost:7155`).
* **Swagger UI (con autenticación Bearer JWT):** `http://localhost:5155/swagger`.

### Paso 3 — Pruebas Unitarias (Backend y Frontend)

**Backend (`xUnit` — 31 pruebas: los 3 escenarios exactos del PDF, límites, rechazos y validadores):**
```powershell
cd backend
dotnet test InterRapidisimo.Logistica.sln
```

**Frontend (`Vitest` — 4 pruebas del motor reactivo de pre-liquidación):**
```powershell
cd frontend
npm install
npx vitest run src/app/services/liquidacion.service.spec.ts
```

### Paso 4 — Frontend (`Angular 22`)

```powershell
cd frontend
npm install
npm start
```
* Aplicación disponible en `http://localhost:4200`.
* Ingrese con `operador.logistico` / `Inter2026*`.

---

## 4. Escenario de Sustentación en Vivo (Parametrización e Idempotencia)

Para validar la regla clave de parametrización sin recompilar ni sobrescribir datos:
1. Modifique directamente en SQL Server cualquier tarifa o porcentaje, por ejemplo:
   ```sql
   UPDATE dbo.ParametrosNegocio SET Valor = 50000 WHERE Clave = 'TARIFA_BASE';
   UPDATE dbo.RangosValorDeclarado SET PorcentajeRecargo = 2.00 WHERE Codigo = 'RANGO_VD_1';
   ```
   *(También disponible vía `PATCH /api/catalogos/parametros/{clave}` con JWT).*
2. Reinicie el backend (o pulse **Actualizar BD** en el panel lateral de Angular sin reiniciar).
3. Verificará que:
   * `LogisticaDataSeeder` **no sobrescribe ni restaura** los valores modificados.
   * Los nuevos cálculos en Frontend y Backend reflejan inmediatamente los nuevos parámetros, mientras que las reimpresiones en el Grid conservan el **snapshot histórico** de las ventas anteriores.

---

## 5. Justificación de Decisiones Arquitectónicas

1. **Arquitectura Hexagonal pura y disciplina de tipado en `.NET 10`:**
   * `Dominio` posee **0 dependencias externas** (ni EF Core ni drivers SQL), concentrando invariantes en Value Objects (`DimensionesPaquete`, `DocumentoIdentidad`, `PersonaEnvio`) y `LiquidacionEnvioService` usando `decimal` con `MidpointRounding.AwayFromZero`.
   * Se habilitó `EnforceCodeStyleInBuild=true` y `.editorconfig` con `IDE0008 = error` prohibiendo el uso de `var` en compilación para garantizar legibilidad estricta en equipo.
2. **Persistencia Híbrida EF Core 10 + Dapper (CQRS pragmático):**
   * **EF Core 10** maneja comandos transaccionales (`EnvioRepository`), catálogos (`AsNoTracking` sin caché stale) y el seeding idempotente solo-inserción.
   * **Dapper** atiende `GET /api/reportes/ventas` (`ReporteVentasDapperRepository`), optimizando la consulta tabular del Grid (HU-05) sin sobrecarga de *change tracking*.
3. **Consecutivo de Remesa seguro en BD (`dbo.SeqNumeroRemesa`):**
   * Se utiliza una secuencia nativa (`START WITH 1000001 INCREMENT BY 1 NO CACHE`) asignada por default en SQL Server, eliminando condiciones de carrera propias de `MAX() + 1` y evitando saltos ante reinicios locales.
4. **Contratos y Excepciones RFC 7807:**
   * `GlobalExceptionHandler` (`IExceptionHandler`) y los eventos `OnChallenge`/`OnForbidden` de `JwtBearerEvents` unifican todas las respuestas de error (`400`, `401`, `403`, `404`, `422`, `500`) bajo el estándar `ProblemDetails`.
5. **Seguridad JWT Bearer y Observación de Evolución Productiva (Cookies `HttpOnly` + Redis):**
   * Para cumplir estrictamente el requerimiento de la prueba (interceptor HTTP adjuntando `Authorization: Bearer <token>`, arquitectura stateless y despliegue sin dependencias extra), el token JWT se gestiona con `Signals` + `sessionStorage` y `authHttpInterceptor`.
   * *Nota arquitectónica para producción pública:* En portales públicos de alto riesgo (ej. Portal Clientes), la evolución recomendada es el patrón **BFF (Backend for Frontend)** emitiendo una **cookie opaca `HttpOnly; Secure; SameSite=Strict`** respaldada por sesiones/JWT en **Redis**, eliminando exposición del token ante XSS y habilitando revocación inmediata en servidor.
6. **Frontend Angular 22 (Standalone, Signals y Hooks HTTP):**
   * Estructura modular por responsabilidades (`api/http/hooks`, `components/ui`, `components/layout`, `pages`, `services`, `state`, `guards`, `utils`) usando `inject()`, `CanActivateFn`, `HttpInterceptorFn`, hooks reutilizables (`useGet`, `useGetMultiple`, `useHttpMutation`), los tres primitivos de reactividad (`signal()`, `computed()`, `effect()`), directivas de sanitización en tiempo real (teclado y `paste`) y vistas dedicadas con `@media print` para Guía/Remesa y Factura (emitida siempre a nombre del remitente).
