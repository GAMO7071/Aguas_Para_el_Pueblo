/* =====================================================================
   RESPALDO DESDE EL SISTEMA: procedimiento Respaldo_Generar
   Ejecutar UNA vez en SSMS sobre Aguas_para_el_Pueblo2 (seleccionar todo y F5).
   Es independiente de RespaldoyRestauracion.sql, que sigue sirviendo igual
   (mismo estándar de carpeta). La restauración sigue siendo manual.

   Carpeta:  C:\Respaldos\AguasPueblo\   (en el equipo donde está SQL Server)
   Nombre:   Aguas_para_el_Pueblo2_APP_AAAAMMDD_HHMMSS.bak
   ===================================================================== */
USE Aguas_para_el_Pueblo2;
GO

CREATE OR ALTER PROCEDURE dbo.Respaldo_Generar
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Carpeta NVARCHAR(260);
    DECLARE @Base SYSNAME;
    DECLARE @Marca NVARCHAR(20);
    DECLARE @Archivo NVARCHAR(400);
    DECLARE @Mensaje NVARCHAR(2000);

    SET @Carpeta = N'C:\Respaldos\AguasPueblo\';
    SET @Base = DB_NAME();
    -- 2026-11-24 23:30:45 -> 20261124_233045
    SET @Marca = REPLACE(REPLACE(REPLACE(CONVERT(NVARCHAR(19), GETDATE(), 120), N'-', N''), N':', N''), N' ', N'_');
    SET @Archivo = @Carpeta + @Base + N'_APP_' + @Marca + N'.bak';

    BEGIN TRY
        -- Crea la carpeta si no existe (si ya existe no pasa nada).
        BEGIN TRY
            EXEC master.dbo.xp_create_subdir @Carpeta;
        END TRY
        BEGIN CATCH
            SET @Mensaje = N'';
        END CATCH

        BACKUP DATABASE @Base
        TO DISK = @Archivo
        WITH INIT, CHECKSUM;

        -- Comprueba que el archivo quedó sano.
        RESTORE VERIFYONLY FROM DISK = @Archivo WITH CHECKSUM;
    END TRY
    BEGIN CATCH
        SET @Mensaje = N'No se pudo generar el respaldo: ' + ERROR_MESSAGE();
        THROW 50006, @Mensaje, 1;
    END CATCH

    SELECT @Archivo AS Archivo;
END
GO
