# Diagrama Entidad-Relación (ER) — Cadena de Valor Logística

Base de datos relacional en **SQL Server** (`InterRapidisimoLogisticaDb`) diseñada para soportar el flujo de admisión, liquidación parametrizada, facturación a nombre del remitente y consulta de ventas.

## Diagrama ER

```mermaid
erDiagram
    USUARIOS ||--o{ ENVIOS : "registra"
    CIUDADES ||--o{ ENVIOS : "origen (remitente)"
    CIUDADES ||--o{ ENVIOS : "destino (destinatario)"

    USUARIOS {
        uniqueidentifier Id PK
        nvarchar NombreUsuario UK
        nvarchar NombreCompleto
        nvarchar Rol
        nvarchar PasswordHash
        bit Activo
        datetime2 FechaCreacionUtc
    }

    CIUDADES {
        int Id PK
        nvarchar CodigoDane UK
        nvarchar Nombre
        nvarchar Departamento
    }

    PARAMETROS_NEGOCIO {
        int Id PK
        nvarchar Clave UK
        decimal Valor
        nvarchar Descripcion
        datetime2 FechaActualizacionUtc
    }

    RANGOS_VALOR_DECLARADO {
        int Id PK
        nvarchar Codigo UK
        decimal ValorMinimoExclusivo
        decimal ValorMaximoInclusivo
        decimal PorcentajeRecargo
        nvarchar Descripcion
    }

    ENVIOS {
        uniqueidentifier Id PK
        bigint NumeroRemesa UK
        datetime2 FechaRegistroUtc
        uniqueidentifier UsuarioId FK
        nvarchar UsuarioRegistro
        tinyint RemitenteTipoDocumento
        nvarchar RemitenteNumeroDocumento
        nvarchar RemitentePrimerNombre
        nvarchar RemitenteSegundoNombre
        nvarchar RemitentePrimerApellido
        nvarchar RemitenteSegundoApellido
        int RemitenteCiudadId FK
        nvarchar RemitenteCiudadNombre
        nvarchar RemitenteDireccion
        nvarchar RemitenteTelefono
        tinyint DestinatarioTipoDocumento
        nvarchar DestinatarioNumeroDocumento
        nvarchar DestinatarioPrimerNombre
        nvarchar DestinatarioSegundoNombre
        nvarchar DestinatarioPrimerApellido
        nvarchar DestinatarioSegundoApellido
        int DestinatarioCiudadId FK
        nvarchar DestinatarioCiudadNombre
        nvarchar DestinatarioDireccion
        nvarchar DestinatarioTelefono
        decimal LargoM
        decimal AnchoM
        decimal AltoM
        decimal VolumenM3
        decimal PesoKg
        decimal ValorDeclarado
        decimal ValorBruto
        decimal PorcentajeValorDeclarado
        decimal CargoValorDeclarado
        decimal Subtotal
        decimal PorcentajeIva
        decimal ValorIva
        decimal TotalPagar
    }
```

## Decisiones de Modelado

1. **Secuencia de Remesa (`dbo.SeqNumeroRemesa`):**
   * Inicia estrictamente en `1000001` con incremento `+1` (`NO CACHE` en local para evitar saltos por reinicio del servicio).
   * Se asigna mediante `DEFAULT (NEXT VALUE FOR dbo.SeqNumeroRemesa)` en `dbo.Envios.NumeroRemesa`, evitando condiciones de carrera por `MAX()+1`.
2. **Idempotencia Solo-Inserción (Sustentación en vivo):**
   * Cada catálogo/parámetro posee clave natural única (`Usuarios.NombreUsuario`, `Ciudades.CodigoDane`, `ParametrosNegocio.Clave`, `RangosValorDeclarado.Codigo`).
   * Tanto `03_seed_idempotente.sql` como el `DataSeeder` en C# validan existencia por clave natural y **nunca ejecutan `UPDATE`**. Cualquier cambio directo en BD sobre tarifas o porcentajes persiste al reiniciar el backend.
3. **Snapshot Histórico en `dbo.Envios`:**
   * Conserva las FKs hacia `Usuarios` y `Ciudades` (origen y destino) para integridad referencial, y almacena el snapshot exacto de ciudad y liquidación (`ValorBruto`, `PorcentajeValorDeclarado`, `CargoValorDeclarado`, `Subtotal`, `PorcentajeIva`, `ValorIva`, `TotalPagar`) para garantizar reimpresiones fieles de guías y facturas aunque luego cambien las tarifas.
   * Optimiza el Grid de Reportes con Dapper (consulta directa indexada por `FechaRegistroUtc DESC`).

## Consultas Útiles para Sustentación en Vivo

```sql
-- Ver parámetros tarifarios vigentes
SELECT Clave, Valor, Descripcion FROM dbo.ParametrosNegocio ORDER BY Clave;

-- Ver rangos de valor declarado vigentes
SELECT Codigo, ValorMinimoExclusivo, ValorMaximoInclusivo, PorcentajeRecargo, Descripcion
FROM dbo.RangosValorDeclarado ORDER BY ValorMaximoInclusivo;

-- Ejemplo de modificación en vivo (no se sobrescribe al reiniciar la API)
-- UPDATE dbo.ParametrosNegocio SET Valor = 50000 WHERE Clave = 'TARIFA_BASE';
-- UPDATE dbo.RangosValorDeclarado SET PorcentajeRecargo = 2.00 WHERE Codigo = 'RANGO_VD_1';

-- Ver últimas remesas generadas
SELECT TOP 20 NumeroRemesa, FechaRegistroUtc, RemitenteCiudadNombre, DestinatarioCiudadNombre,
       PesoKg, ValorDeclarado, ValorBruto, CargoValorDeclarado, ValorIva, TotalPagar
FROM dbo.Envios
ORDER BY FechaRegistroUtc DESC;
```
