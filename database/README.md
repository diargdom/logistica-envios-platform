# Base de Datos — Guía de Instalación y Portabilidad

Esta carpeta permite levantar y poblar la base de datos **`InterRapidisimoLogisticaDb`** en cualquier instancia de **SQL Server** (local, máquina de la empresa, Docker o ambiente del evaluador) en menos de 1 minuto.

## Contenido
* [diagrama-er.md](./diagrama-er.md): Diagrama Entidad-Relación, decisiones de modelado y queries de verificación en vivo.
* `scripts/01_crear_base_de_datos.sql`: Crea la base de datos si no existe.
* `scripts/02_crear_esquema_y_secuencia.sql`: Crea `dbo.SeqNumeroRemesa` (inicio `1000001`), las 5 tablas, PKs, FKs, constraints e índices.
* `scripts/03_seed_idempotente.sql`: Carga inicial **solo-inserción** (`IF NOT EXISTS` por clave/código) del usuario de prueba (BCrypt), 6 parámetros tarifarios, 5 rangos de valor declarado y las 32 ciudades capitales de Colombia.

## Opción A — Ejecutar desde PowerShell / `sqlcmd` (recomendado en cualquier PC)

Reemplaza `.\SQLEXPRESS` por el servidor SQL Server de tu máquina (ej. `localhost`, `(localdb)\MSSQLLocalDB` o `localhost,1433`):

```powershell
$server = ".\SQLEXPRESS"
sqlcmd -S $server -E -C -i .\database\scripts\01_crear_base_de_datos.sql
sqlcmd -S $server -E -C -i .\database\scripts\02_crear_esquema_y_secuencia.sql
sqlcmd -S $server -E -C -i .\database\scripts\03_seed_idempotente.sql
```

*(Si usas SQL Server en Docker con `docker-compose up -d`, reemplaza `-E` por `-U sa -P "YourStrong!Passw0rd2026"` y `-S localhost,1433`).*

## Opción B — Ejecutar desde SQL Server Management Studio (SSMS)
1. Conéctate a tu instancia local de SQL Server.
2. Abre y ejecuta en orden: `01_crear_base_de_datos.sql`, `02_crear_esquema_y_secuencia.sql` y `03_seed_idempotente.sql`.

## Opción C — Migración y Seeding automático desde el Backend (.NET 10)
Al iniciar `InterRapidisimo.Logistica.Api`, el `DataSeeder` de la capa de Infraestructura también aplica el seeding **idempotente solo-inserción** (nunca sobrescribe registros ya existentes o modificados).

## Credenciales del Usuario de Prueba Sembrado
* **Usuario:** `operador.logistico`
* **Contraseña:** `Inter2026*`
* **Rol:** `OperadorLogistico`
*(La contraseña se almacena cifrada con hash BCrypt, nunca en texto plano).*

## Verificación de Idempotencia (Escenario de Sustentación)
1. Ejecuta `UPDATE dbo.ParametrosNegocio SET Valor = 50000 WHERE Clave = 'TARIFA_BASE';`
2. Vuelve a ejecutar `03_seed_idempotente.sql` o reinicia la API `.NET 10`.
3. Comprueba con `SELECT Clave, Valor FROM dbo.ParametrosNegocio WHERE Clave = 'TARIFA_BASE';` que el valor sigue siendo `50000` (no se restaura).
