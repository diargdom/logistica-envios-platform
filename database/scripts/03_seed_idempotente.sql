/* ============================================================================
   Script 03: Data Seeding Idempotente (SOLO-INSERCIÓN)
   Regla crítica: Valida existencia por clave natural y NUNCA sobrescribe
   registros existentes aunque sus valores hayan sido modificados en BD.
   ============================================================================ */
USE [InterRapidisimoLogisticaDb];
GO

SET NOCOUNT ON;

-- 1. Usuario de prueba inicial (operador.logistico / Inter2026*, hash BCrypt cost 11)
IF NOT EXISTS (SELECT 1 FROM [dbo].[Usuarios] WHERE [NombreUsuario] = N'operador.logistico')
BEGIN
    INSERT INTO [dbo].[Usuarios] ([Id], [NombreUsuario], [NombreCompleto], [Rol], [PasswordHash], [Activo], [FechaCreacionUtc])
    VALUES (
        NEWID(),
        N'operador.logistico',
        N'Operador Logístico Inter Rapidísimo',
        N'OperadorLogistico',
        N'$2a$11$lGhIVRxi4rdo.EkmWPqBYOYntXUL.AdNuM7Lg0kl3Xv6pniTYnrC.',
        1,
        SYSUTCDATETIME()
    );
END
GO

-- 2. Parámetros de negocio (Solo-inserción por Clave)
DECLARE @Parametros TABLE (
    [Clave]       NVARCHAR(60),
    [Valor]       DECIMAL(18, 4),
    [Descripcion] NVARCHAR(250)
);

INSERT INTO @Parametros ([Clave], [Valor], [Descripcion])
VALUES
    (N'TARIFA_BASE',            45000.0000, N'Tarifa base fija en COP para envíos hasta el peso base'),
    (N'PESO_BASE_KG',               5.0000, N'Peso base incluido en la tarifa inicial (kilogramos)'),
    (N'VALOR_KG_ADICIONAL',      2000.0000, N'Valor en COP por cada kilogramo que exceda el peso base'),
    (N'VALOR_DECLARADO_MAXIMO', 1500000.0000, N'Tope máximo permitido de valor declarado en COP'),
    (N'LIMITE_VOLUMETRICO_M3',      1.2000, N'Límite máximo volumétrico permitido en metros cúbicos (m³)'),
    (N'PORCENTAJE_IVA',            19.0000, N'Porcentaje de impuesto IVA aplicable sobre el subtotal liquidado');

INSERT INTO [dbo].[ParametrosNegocio] ([Clave], [Valor], [Descripcion], [FechaActualizacionUtc])
SELECT p.[Clave], p.[Valor], p.[Descripcion], SYSUTCDATETIME()
FROM @Parametros p
WHERE NOT EXISTS (
    SELECT 1 FROM [dbo].[ParametrosNegocio] t WHERE t.[Clave] = p.[Clave]
);
GO

-- 3. Rangos y porcentajes de cargo por valor declarado (Solo-inserción por Codigo)
DECLARE @Rangos TABLE (
    [Codigo]               NVARCHAR(30),
    [ValorMinimoExclusivo] DECIMAL(18, 2),
    [ValorMaximoInclusivo] DECIMAL(18, 2),
    [PorcentajeRecargo]    DECIMAL(5, 2),
    [Descripcion]          NVARCHAR(150)
);

INSERT INTO @Rangos ([Codigo], [ValorMinimoExclusivo], [ValorMaximoInclusivo], [PorcentajeRecargo], [Descripcion])
VALUES
    (N'RANGO_VD_1',       0.00,  100000.00, 1.00, N'Hasta $100.000'),
    (N'RANGO_VD_2',  100000.00,  500000.00, 1.50, N'Mayor a $100.000 hasta $500.000'),
    (N'RANGO_VD_3',  500000.00,  750000.00, 2.50, N'Mayor a $500.000 hasta $750.000'),
    (N'RANGO_VD_4',  750000.00, 1000000.00, 3.00, N'Mayor a $750.000 hasta $1.000.000'),
    (N'RANGO_VD_5', 1000000.00, 1500000.00, 4.00, N'Mayor a $1.000.000 hasta $1.500.000');

INSERT INTO [dbo].[RangosValorDeclarado] ([Codigo], [ValorMinimoExclusivo], [ValorMaximoInclusivo], [PorcentajeRecargo], [Descripcion])
SELECT r.[Codigo], r.[ValorMinimoExclusivo], r.[ValorMaximoInclusivo], r.[PorcentajeRecargo], r.[Descripcion]
FROM @Rangos r
WHERE NOT EXISTS (
    SELECT 1 FROM [dbo].[RangosValorDeclarado] t WHERE t.[Codigo] = r.[Codigo]
);
GO

-- 4. Catálogo de las 32 ciudades capitales de Colombia (Solo-inserción por CodigoDane)
DECLARE @Ciudades TABLE (
    [CodigoDane]   NVARCHAR(10),
    [Nombre]       NVARCHAR(100),
    [Departamento] NVARCHAR(100)
);

INSERT INTO @Ciudades ([CodigoDane], [Nombre], [Departamento])
VALUES
    (N'81001', N'Arauca',                N'Arauca'),
    (N'63001', N'Armenia',               N'Quindío'),
    (N'08001', N'Barranquilla',          N'Atlántico'),
    (N'11001', N'Bogotá D.C.',           N'Bogotá D.C. / Cundinamarca'),
    (N'68001', N'Bucaramanga',           N'Santander'),
    (N'76001', N'Cali',                  N'Valle del Cauca'),
    (N'13001', N'Cartagena de Indias',   N'Bolívar'),
    (N'54001', N'Cúcuta',                N'Norte de Santander'),
    (N'18001', N'Florencia',             N'Caquetá'),
    (N'73001', N'Ibagué',                N'Tolima'),
    (N'94001', N'Inírida',               N'Guainía'),
    (N'91001', N'Leticia',               N'Amazonas'),
    (N'17001', N'Manizales',             N'Caldas'),
    (N'05001', N'Medellín',              N'Antioquia'),
    (N'97001', N'Mitú',                  N'Vaupés'),
    (N'86001', N'Mocoa',                 N'Putumayo'),
    (N'23001', N'Montería',              N'Córdoba'),
    (N'41001', N'Neiva',                 N'Huila'),
    (N'52001', N'Pasto',                 N'Nariño'),
    (N'66001', N'Pereira',               N'Risaralda'),
    (N'19001', N'Popayán',               N'Cauca'),
    (N'99001', N'Puerto Carreño',        N'Vichada'),
    (N'27001', N'Quibdó',                N'Chocó'),
    (N'44001', N'Riohacha',              N'La Guajira'),
    (N'88001', N'San Andrés',            N'Archipiélago de San Andrés, Providencia y Santa Catalina'),
    (N'95001', N'San José del Guaviare', N'Guaviare'),
    (N'47001', N'Santa Marta',           N'Magdalena'),
    (N'70001', N'Sincelejo',             N'Sucre'),
    (N'15001', N'Tunja',                 N'Boyacá'),
    (N'20001', N'Valledupar',            N'Cesar'),
    (N'50001', N'Villavicencio',         N'Meta'),
    (N'85001', N'Yopal',                 N'Casanare');

INSERT INTO [dbo].[Ciudades] ([CodigoDane], [Nombre], [Departamento])
SELECT c.[CodigoDane], c.[Nombre], c.[Departamento]
FROM @Ciudades c
WHERE NOT EXISTS (
    SELECT 1 FROM [dbo].[Ciudades] t WHERE t.[CodigoDane] = c.[CodigoDane]
);
GO

PRINT 'Data Seeding idempotente (solo-inserción) completado correctamente.';
GO
