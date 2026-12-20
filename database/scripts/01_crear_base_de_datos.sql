/* ============================================================================
   Script 01: Creación idempotente de la base de datos
   Motor: SQL Server (2019 / 2022 / Express / LocalDB)
   ============================================================================ */
IF DB_ID(N'InterRapidisimoLogisticaDb') IS NULL
BEGIN
    CREATE DATABASE [InterRapidisimoLogisticaDb];
    PRINT 'Base de datos [InterRapidisimoLogisticaDb] creada correctamente.';
END
ELSE
BEGIN
    PRINT 'La base de datos [InterRapidisimoLogisticaDb] ya existe. Sin cambios.';
END
GO
