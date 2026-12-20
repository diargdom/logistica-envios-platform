/* ============================================================================
   Script 02: Creación idempotente de secuencia, tablas, llaves e índices
   Base de datos: InterRapidisimoLogisticaDb
   ============================================================================ */
USE [InterRapidisimoLogisticaDb];
GO

-- 1. Secuencia para consecutivo de Remesa (inicia estrictamente en 1000001)
IF OBJECT_ID(N'dbo.SeqNumeroRemesa', N'SO') IS NULL
BEGIN
    CREATE SEQUENCE [dbo].[SeqNumeroRemesa]
        AS BIGINT
        START WITH 1000001
        INCREMENT BY 1
        NO CACHE;
    PRINT 'Secuencia [dbo].[SeqNumeroRemesa] creada (inicio: 1000001).';
END
GO

-- 2. Tabla de Usuarios
IF OBJECT_ID(N'dbo.Usuarios', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Usuarios] (
        [Id]               UNIQUEIDENTIFIER NOT NULL,
        [NombreUsuario]    NVARCHAR(80)     NOT NULL,
        [NombreCompleto]   NVARCHAR(150)    NOT NULL,
        [Rol]              NVARCHAR(40)     NOT NULL,
        [PasswordHash]     NVARCHAR(255)    NOT NULL,
        [Activo]           BIT              NOT NULL CONSTRAINT [DF_Usuarios_Activo] DEFAULT (1),
        [FechaCreacionUtc] DATETIME2(7)     NOT NULL CONSTRAINT [DF_Usuarios_FechaCreacionUtc] DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_Usuarios] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [UQ_Usuarios_NombreUsuario] UNIQUE NONCLUSTERED ([NombreUsuario] ASC)
    );
    PRINT 'Tabla [dbo].[Usuarios] creada.';
END
GO

-- 3. Tabla de Ciudades (Catálogo de capitales de Colombia)
IF OBJECT_ID(N'dbo.Ciudades', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Ciudades] (
        [Id]           INT           IDENTITY(1,1) NOT NULL,
        [CodigoDane]   NVARCHAR(10)  NOT NULL,
        [Nombre]       NVARCHAR(100) NOT NULL,
        [Departamento] NVARCHAR(100) NOT NULL,
        CONSTRAINT [PK_Ciudades] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [UQ_Ciudades_CodigoDane] UNIQUE NONCLUSTERED ([CodigoDane] ASC)
    );
    CREATE NONCLUSTERED INDEX [IX_Ciudades_Nombre] ON [dbo].[Ciudades] ([Nombre] ASC);
    PRINT 'Tabla [dbo].[Ciudades] creada.';
END
GO

-- 4. Tabla de Parámetros de Negocio (editables en vivo sin recompilar)
IF OBJECT_ID(N'dbo.ParametrosNegocio', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[ParametrosNegocio] (
        [Id]                    INT            IDENTITY(1,1) NOT NULL,
        [Clave]                 NVARCHAR(60)   NOT NULL,
        [Valor]                 DECIMAL(18, 4) NOT NULL,
        [Descripcion]           NVARCHAR(250)  NOT NULL,
        [FechaActualizacionUtc] DATETIME2(7)   NOT NULL CONSTRAINT [DF_ParametrosNegocio_FechaActualizacionUtc] DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT [PK_ParametrosNegocio] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [UQ_ParametrosNegocio_Clave] UNIQUE NONCLUSTERED ([Clave] ASC)
    );
    PRINT 'Tabla [dbo].[ParametrosNegocio] creada.';
END
GO

-- 5. Tabla de Rangos de Cargo por Valor Declarado (editables en vivo sin recompilar)
IF OBJECT_ID(N'dbo.RangosValorDeclarado', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[RangosValorDeclarado] (
        [Id]                   INT            IDENTITY(1,1) NOT NULL,
        [Codigo]               NVARCHAR(30)   NOT NULL,
        [ValorMinimoExclusivo] DECIMAL(18, 2) NOT NULL,
        [ValorMaximoInclusivo] DECIMAL(18, 2) NOT NULL,
        [PorcentajeRecargo]    DECIMAL(5, 2)  NOT NULL,
        [Descripcion]          NVARCHAR(150)  NOT NULL,
        CONSTRAINT [PK_RangosValorDeclarado] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [UQ_RangosValorDeclarado_Codigo] UNIQUE NONCLUSTERED ([Codigo] ASC),
        CONSTRAINT [CK_RangosValorDeclarado_Limites] CHECK ([ValorMaximoInclusivo] > [ValorMinimoExclusivo]),
        CONSTRAINT [CK_RangosValorDeclarado_Porcentaje] CHECK ([PorcentajeRecargo] >= 0)
    );
    PRINT 'Tabla [dbo].[RangosValorDeclarado] creada.';
END
GO

-- 6. Tabla de Envíos (Admisión, Liquidación y Snapshot de Facturación/Remesa)
IF OBJECT_ID(N'dbo.Envios', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Envios] (
        [Id]                          UNIQUEIDENTIFIER NOT NULL,
        [NumeroRemesa]                BIGINT           NOT NULL CONSTRAINT [DF_Envios_NumeroRemesa] DEFAULT (NEXT VALUE FOR [dbo].[SeqNumeroRemesa]),
        [FechaRegistroUtc]            DATETIME2(7)     NOT NULL CONSTRAINT [DF_Envios_FechaRegistroUtc] DEFAULT (SYSUTCDATETIME()),
        [UsuarioId]                   UNIQUEIDENTIFIER NOT NULL,
        [UsuarioRegistro]             NVARCHAR(80)     NOT NULL,

        -- Remitente (Origen y titular obligatorio de la factura)
        [RemitenteTipoDocumento]      TINYINT          NOT NULL,
        [RemitenteNumeroDocumento]    NVARCHAR(20)     NOT NULL,
        [RemitentePrimerNombre]       NVARCHAR(60)     NOT NULL,
        [RemitenteSegundoNombre]      NVARCHAR(60)     NULL,
        [RemitentePrimerApellido]     NVARCHAR(60)     NOT NULL,
        [RemitenteSegundoApellido]    NVARCHAR(60)     NULL,
        [RemitenteCiudadId]           INT              NOT NULL,
        [RemitenteCiudadNombre]       NVARCHAR(100)    NOT NULL,
        [RemitenteDireccion]          NVARCHAR(200)    NOT NULL,
        [RemitenteTelefono]           NVARCHAR(20)     NOT NULL,

        -- Destinatario (Destino)
        [DestinatarioTipoDocumento]   TINYINT          NOT NULL,
        [DestinatarioNumeroDocumento] NVARCHAR(20)     NOT NULL,
        [DestinatarioPrimerNombre]    NVARCHAR(60)     NOT NULL,
        [DestinatarioSegundoNombre]   NVARCHAR(60)     NULL,
        [DestinatarioPrimerApellido]  NVARCHAR(60)     NOT NULL,
        [DestinatarioSegundoApellido] NVARCHAR(60)     NULL,
        [DestinatarioCiudadId]        INT              NOT NULL,
        [DestinatarioCiudadNombre]    NVARCHAR(100)    NOT NULL,
        [DestinatarioDireccion]       NVARCHAR(200)    NOT NULL,
        [DestinatarioTelefono]        NVARCHAR(20)     NOT NULL,

        -- Paquete
        [LargoM]                      DECIMAL(10, 4)   NOT NULL,
        [AnchoM]                      DECIMAL(10, 4)   NOT NULL,
        [AltoM]                       DECIMAL(10, 4)   NOT NULL,
        [VolumenM3]                   DECIMAL(10, 4)   NOT NULL,
        [PesoKg]                      DECIMAL(10, 3)   NOT NULL,
        [ValorDeclarado]              DECIMAL(18, 2)   NOT NULL,

        -- Snapshot histórico de liquidación
        [ValorBruto]                  DECIMAL(18, 2)   NOT NULL,
        [PorcentajeValorDeclarado]    DECIMAL(5, 2)    NOT NULL,
        [CargoValorDeclarado]         DECIMAL(18, 2)   NOT NULL,
        [Subtotal]                    DECIMAL(18, 2)   NOT NULL,
        [PorcentajeIva]               DECIMAL(5, 2)    NOT NULL,
        [ValorIva]                    DECIMAL(18, 2)   NOT NULL,
        [TotalPagar]                  DECIMAL(18, 2)   NOT NULL,

        CONSTRAINT [PK_Envios] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [UQ_Envios_NumeroRemesa] UNIQUE NONCLUSTERED ([NumeroRemesa] ASC),
        CONSTRAINT [FK_Envios_Usuarios] FOREIGN KEY ([UsuarioId]) REFERENCES [dbo].[Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Envios_Ciudades_Remitente] FOREIGN KEY ([RemitenteCiudadId]) REFERENCES [dbo].[Ciudades] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Envios_Ciudades_Destinatario] FOREIGN KEY ([DestinatarioCiudadId]) REFERENCES [dbo].[Ciudades] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [CK_Envios_PesoPositivo] CHECK ([PesoKg] > 0),
        CONSTRAINT [CK_Envios_VolumenPositivo] CHECK ([VolumenM3] > 0),
        CONSTRAINT [CK_Envios_ValorDeclaradoPositivo] CHECK ([ValorDeclarado] > 0)
    );

    CREATE NONCLUSTERED INDEX [IX_Envios_FechaRegistroUtc] ON [dbo].[Envios] ([FechaRegistroUtc] DESC);
    CREATE NONCLUSTERED INDEX [IX_Envios_UsuarioId] ON [dbo].[Envios] ([UsuarioId] ASC);
    PRINT 'Tabla [dbo].[Envios] creada.';
END
GO
