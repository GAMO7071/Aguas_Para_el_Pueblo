/* =====================================================================
   RESPALDO Y RESTAURACIÓN DE Aguas_para_el_Pueblo2   (tarjetas 10 y 40)
   Ejecutar CADA PARTE por separado: seleccionarla y presionar F5.

   Estándar de nombre:  Aguas_para_el_Pueblo2_AAAAMMDD_HHMM.bak
   Carpeta:             C:\Respaldos\AguasPueblo\
   ===================================================================== */

/* ---------------------------------------------------------------------
   PARTE 0. Datos del servidor (solo consulta)
   --------------------------------------------------------------------- */
SELECT @@SERVERNAME AS Servidor, SERVERPROPERTY('Edition') AS Edicion;
GO  


/* ---------------------------------------------------------------------
   PARTE 1. RESPALDO MANUAL COMPLETO
   Crea la carpeta si no existe y genera el .bak con fecha y hora.
   --------------------------------------------------------------------- */
USE master;
GO
EXEC master.dbo.xp_create_subdir N'C:\Respaldos\AguasPueblo';
GO
DECLARE @Archivo NVARCHAR(400);
   SET @Archivo = N'C:\Respaldos\AguasPueblo\Aguas_para_el_Pueblo2_COMPLETO_'

BACKUP DATABASE Aguas_para_el_Pueblo2
TO DISK = @Archivo
WITH INIT, CHECKSUM, STATS = 10,
     NAME = N'Respaldo completo de Aguas_para_el_Pueblo2';

PRINT 'Respaldo creado en: ' + @Archivo;
GO


/* ---------------------------------------------------------------------
   PARTE 2. VERIFICAR EL ÚLTIMO RESPALDO
   Busca solo el último respaldo hecho y comprueba que el archivo está sano.
   --------------------------------------------------------------------- */
USE master;
GO
DECLARE @Archivo NVARCHAR(400);

SELECT TOP 1 @Archivo = bmf.physical_device_name
FROM msdb.dbo.backupset bs
INNER JOIN msdb.dbo.backupmediafamily bmf ON bmf.media_set_id = bs.media_set_id
WHERE bs.database_name = 'Aguas_para_el_Pueblo2' AND bs.type = 'D'
ORDER BY bs.backup_finish_date DESC;

PRINT 'Verificando: ' + @Archivo;
RESTORE VERIFYONLY FROM DISK = @Archivo WITH CHECKSUM;
GO


/* ---------------------------------------------------------------------
   PARTE 3. RESTAURAR EL ÚLTIMO RESPALDO COMO BASE DE PRUEBA
   No toca la base real: crea Aguas_para_el_Pueblo2_Prueba.
   (Se asume una base con un archivo de datos y uno de registro.)
   --------------------------------------------------------------------- */
USE master;
GO
DECLARE @Archivo NVARCHAR(400);
DECLARE @LogicoDatos NVARCHAR(128);
DECLARE @LogicoLog NVARCHAR(128);
DECLARE @RutaDatos NVARCHAR(260);
DECLARE @RutaLog NVARCHAR(260);
DECLARE @CarpetaDatos NVARCHAR(260);
DECLARE @CarpetaLog NVARCHAR(260);
DECLARE @Comando NVARCHAR(MAX);

SELECT TOP 1 @Archivo = bmf.physical_device_name
FROM msdb.dbo.backupset bs
INNER JOIN msdb.dbo.backupmediafamily bmf ON bmf.media_set_id = bs.media_set_id
WHERE bs.database_name = 'Aguas_para_el_Pueblo2' AND bs.type = 'D'
ORDER BY bs.backup_finish_date DESC;

SELECT @LogicoDatos = name, @RutaDatos = physical_name
FROM sys.master_files
WHERE database_id = DB_ID('Aguas_para_el_Pueblo2') AND type = 0;

SELECT @LogicoLog = name, @RutaLog = physical_name
FROM sys.master_files
WHERE database_id = DB_ID('Aguas_para_el_Pueblo2') AND type = 1;

SET @CarpetaDatos = LEFT(@RutaDatos, LEN(@RutaDatos) - CHARINDEX('\', REVERSE(@RutaDatos)) + 1);
SET @CarpetaLog = LEFT(@RutaLog, LEN(@RutaLog) - CHARINDEX('\', REVERSE(@RutaLog)) + 1);

SET @Comando = N'RESTORE DATABASE Aguas_para_el_Pueblo2_Prueba FROM DISK = N''' + @Archivo
    + N''' WITH MOVE N''' + @LogicoDatos + N''' TO N''' + @CarpetaDatos + N'Aguas_para_el_Pueblo2_Prueba.mdf'''
    + N', MOVE N''' + @LogicoLog + N''' TO N''' + @CarpetaLog + N'Aguas_para_el_Pueblo2_Prueba_log.ldf'''
    + N', REPLACE, STATS = 10;';

PRINT @Comando;
EXEC sp_executesql @Comando;
GO


/* ---------------------------------------------------------------------
   PARTE 4. COMPROBAR QUE LA RESTAURADA TIENE LO MISMO QUE LA ORIGINAL
   Cada fila debe tener Original = Restaurada.
   --------------------------------------------------------------------- */
SELECT 'Usuarios' AS Tabla,
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2.dbo.Usuarios) AS Original,
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2_Prueba.dbo.Usuarios) AS Restaurada
UNION ALL
SELECT 'Categoria',
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2.dbo.Categoria),
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2_Prueba.dbo.Categoria)
UNION ALL
SELECT 'Proveedores',
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2.dbo.Proveedores),
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2_Prueba.dbo.Proveedores)
UNION ALL
SELECT 'Presupuesto',
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2.dbo.Presupuesto),
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2_Prueba.dbo.Presupuesto)
UNION ALL
SELECT 'Proyecto',
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2.dbo.Proyecto),
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2_Prueba.dbo.Proyecto)
UNION ALL
SELECT 'Subproyecto',
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2.dbo.Subproyecto),
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2_Prueba.dbo.Subproyecto)
UNION ALL
SELECT 'Ingresos',
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2.dbo.Ingresos),
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2_Prueba.dbo.Ingresos)
UNION ALL
SELECT 'Egresos',
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2.dbo.Egresos),
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2_Prueba.dbo.Egresos)
UNION ALL
SELECT 'Reportes',
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2.dbo.Reportes),
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2_Prueba.dbo.Reportes)
UNION ALL
SELECT 'Auditoria',
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2.dbo.Auditoria),
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2_Prueba.dbo.Auditoria)
UNION ALL
SELECT 'Procedimientos almacenados',
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2.sys.procedures),
       (SELECT COUNT(*) FROM Aguas_para_el_Pueblo2_Prueba.sys.procedures);
GO


/* ---------------------------------------------------------------------
   PARTE 5. BORRAR LA BASE DE PRUEBA (cuando ya se comprobó)
   --------------------------------------------------------------------- */
USE master;
GO
ALTER DATABASE Aguas_para_el_Pueblo2_Prueba SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
DROP DATABASE Aguas_para_el_Pueblo2_Prueba;
GO


/* ---------------------------------------------------------------------
   PARTE 6 (EMERGENCIA). Restaurar SOBRE la base real.
   NO ejecutar si no hace falta: reemplaza todo lo que haya en la base.
   Reemplazar el nombre del archivo por el .bak que se quiere recuperar.
   --------------------------------------------------------------------- */
/*
USE master;
GO
ALTER DATABASE Aguas_para_el_Pueblo2 SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
RESTORE DATABASE Aguas_para_el_Pueblo2
FROM DISK = N'C:\Respaldos\AguasPueblo\Aguas_para_el_Pueblo2_AAAAMMDD_HHMM.bak'
WITH REPLACE, STATS = 10;
ALTER DATABASE Aguas_para_el_Pueblo2 SET MULTI_USER;
GO
*/