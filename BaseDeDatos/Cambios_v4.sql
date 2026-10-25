/* =====================================================================
   Aguas para el Pueblo - Cambios v4 a la base de datos

   Motivo: "eliminar" un ingreso o un egreso (CU-09 y CU-13) significa
   ANULARLO (cambiar su estado), no borrarlo, para no perder el rastro
   contable. Por eso Ingresos y Egresos necesitan la columna Estado,
   igual que las demas tablas ('Activo' o 'Inactivo').

   Requisito: haber ejecutado antes Aguas_para_el_Pueblo_v3.sql
   Orden de ejecucion: v3, Cambios_v4, Procedimientos_Semana1,
   luego los procedimientos de las semanas siguientes.

   Se puede ejecutar de nuevo sin borrar nada.
   ===================================================================== */

USE Aguas_para_el_Pueblo2;
GO

-- Ingresos: columna Estado (los ingresos que ya existen quedan 'Activo')
IF COL_LENGTH('Ingresos', 'Estado') IS NULL
BEGIN
    ALTER TABLE Ingresos
        ADD Estado VARCHAR(10) NOT NULL
        CONSTRAINT DF_Ingresos_Estado DEFAULT 'Activo';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Ingresos_Estado')
BEGIN
    ALTER TABLE Ingresos
        ADD CONSTRAINT CK_Ingresos_Estado CHECK (Estado IN ('Activo', 'Inactivo'));
END
GO

-- Egresos: columna Estado (los egresos que ya existen quedan 'Activo')
IF COL_LENGTH('Egresos', 'Estado') IS NULL
BEGIN
    ALTER TABLE Egresos
        ADD Estado VARCHAR(10) NOT NULL
        CONSTRAINT DF_Egresos_Estado DEFAULT 'Activo';
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_Egresos_Estado')
BEGIN
    ALTER TABLE Egresos
        ADD CONSTRAINT CK_Egresos_Estado CHECK (Estado IN ('Activo', 'Inactivo'));
END
GO

/*Comprobacion (quitar los -- para ejecutar):
   SELECT TABLE_NAME, COLUMN_NAME, COLUMN_DEFAULT
   FROM INFORMATION_SCHEMA.COLUMNS
   WHERE COLUMN_NAME = 'Estado' AND TABLE_NAME IN ('Ingresos', 'Egresos');
*/