USE Aguas_para_el_Pueblo2;
GO

/* ================================================================
   SEMANA 3
   Cambio a la tabla Reportes: guardar el período del reporte
   (para poder volver a verlo desde el historial)
   ================================================================ */
IF COL_LENGTH('Reportes', 'FechaDesde') IS NULL
    ALTER TABLE Reportes ADD FechaDesde DATE NULL;
GO
IF COL_LENGTH('Reportes', 'FechaHasta') IS NULL
    ALTER TABLE Reportes ADD FechaHasta DATE NULL;
GO

/* ================================================================
   AUDITORIA: consulta con filtros (CU-29)
   ================================================================ */
CREATE OR ALTER PROCEDURE Auditoria_Listar
    @FechaDesde     DATE = NULL,
    @FechaHasta     DATE = NULL,
    @CodigoUsuario  INT = NULL,
    @CodigoProyecto INT = NULL,
    @Modulo         VARCHAR(50) = NULL,
    @Texto          VARCHAR(100) = NULL
AS
BEGIN
    SELECT a.CodigoAuditoria, a.Fecha, a.CodigoUsuario, u.Nombre AS NombreUsuario,
           a.CodigoProyecto, p.Nombre AS NombreProyecto, a.Accion, a.Modulo
    FROM Auditoria a
    INNER JOIN Usuarios u ON u.CodigoUsuario = a.CodigoUsuario
    LEFT JOIN Proyecto p ON p.CodigoProyecto = a.CodigoProyecto
    WHERE (@FechaDesde IS NULL OR a.Fecha >= @FechaDesde)
      AND (@FechaHasta IS NULL OR a.Fecha < DATEADD(DAY, 1, @FechaHasta))
      AND (@CodigoUsuario IS NULL OR a.CodigoUsuario = @CodigoUsuario)
      AND (@CodigoProyecto IS NULL OR a.CodigoProyecto = @CodigoProyecto)
      AND (@Modulo IS NULL OR a.Modulo = @Modulo)
      AND (@Texto IS NULL OR @Texto = ''
           OR a.Accion LIKE '%' + @Texto + '%'
           OR u.Nombre LIKE '%' + @Texto + '%')
    ORDER BY a.Fecha DESC, a.CodigoAuditoria DESC;
END
GO

/* ================================================================
   REPORTES: datos para el reporte financiero (CU-26)
   Solo ingresos y egresos Activos. El balance lo calcula Negocio.
   ================================================================ */
CREATE OR ALTER PROCEDURE Reporte_Ingresos
    @FechaDesde     DATE,
    @FechaHasta     DATE,
    @CodigoProyecto INT = NULL
AS
BEGIN
    SELECT i.CodigoIngreso, i.Fecha, i.CodigoProyecto, p.Nombre AS NombreProyecto,
           c.Nombre AS NombreCategoria, i.FormaPago, i.Monto, i.Descripcion
    FROM Ingresos i
    INNER JOIN Proyecto p ON p.CodigoProyecto = i.CodigoProyecto
    INNER JOIN Categoria c ON c.CodigoCategoria = i.CodigoCategoria
    WHERE i.Estado = 'Activo'
      AND i.Fecha BETWEEN @FechaDesde AND @FechaHasta
      AND (@CodigoProyecto IS NULL OR i.CodigoProyecto = @CodigoProyecto)
    ORDER BY i.Fecha, i.CodigoIngreso;
END
GO

CREATE OR ALTER PROCEDURE Reporte_Egresos
    @FechaDesde     DATE,
    @FechaHasta     DATE,
    @CodigoProyecto INT = NULL
AS
BEGIN
    SELECT e.CodigoEgreso, e.Fecha, s.CodigoProyecto, p.Nombre AS NombreProyecto,
           s.Nombre AS NombreSubproyecto, pv.Nombre AS NombreProveedor,
           c.Nombre AS NombreCategoria, e.FormaPago, e.Monto, e.Descripcion
    FROM Egresos e
    INNER JOIN Subproyecto s ON s.CodigoSubproyecto = e.CodigoSubproyecto
    INNER JOIN Proyecto p ON p.CodigoProyecto = s.CodigoProyecto
    INNER JOIN Proveedores pv ON pv.CodigoProveedor = e.CodigoProveedor
    INNER JOIN Categoria c ON c.CodigoCategoria = e.CodigoCategoria
    WHERE e.Estado = 'Activo'
      AND e.Fecha BETWEEN @FechaDesde AND @FechaHasta
      AND (@CodigoProyecto IS NULL OR s.CodigoProyecto = @CodigoProyecto)
    ORDER BY e.Fecha, e.CodigoEgreso;
END
GO

/* ================================================================
   REPORTES: historial (CU-26 guarda, CU-27 y CU-28 consultan)
   ================================================================ */
CREATE OR ALTER PROCEDURE Reporte_Insertar
    @Tipo           VARCHAR(20),
    @FechaDesde     DATE,
    @FechaHasta     DATE,
    @CodigoProyecto INT = NULL,
    @CodigoUsuario  INT
AS
BEGIN
    INSERT INTO Reportes (Tipo, CodigoProyecto, CodigoUsuario, FechaDesde, FechaHasta)
    VALUES (@Tipo, @CodigoProyecto, @CodigoUsuario, @FechaDesde, @FechaHasta);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS CodigoReporte;
END
GO

CREATE OR ALTER PROCEDURE Reporte_Listar
    @CodigoProyecto INT = NULL,
    @FechaDesde     DATE = NULL,
    @FechaHasta     DATE = NULL
AS
BEGIN
    SELECT r.CodigoReporte, r.Tipo, r.FechaGeneracion, r.CodigoProyecto,
           p.Nombre AS NombreProyecto, r.CodigoUsuario, u.Nombre AS NombreUsuario,
           r.FechaDesde, r.FechaHasta
    FROM Reportes r
    INNER JOIN Usuarios u ON u.CodigoUsuario = r.CodigoUsuario
    LEFT JOIN Proyecto p ON p.CodigoProyecto = r.CodigoProyecto
    WHERE (@CodigoProyecto IS NULL OR r.CodigoProyecto = @CodigoProyecto)
      AND (@FechaDesde IS NULL OR r.FechaGeneracion >= @FechaDesde)
      AND (@FechaHasta IS NULL OR r.FechaGeneracion < DATEADD(DAY, 1, @FechaHasta))
    ORDER BY r.FechaGeneracion DESC, r.CodigoReporte DESC;
END
GO

CREATE OR ALTER PROCEDURE Reporte_ObtenerPorCodigo
    @CodigoReporte INT
AS
BEGIN
    SELECT r.CodigoReporte, r.Tipo, r.FechaGeneracion, r.CodigoProyecto,
           p.Nombre AS NombreProyecto, r.CodigoUsuario, u.Nombre AS NombreUsuario,
           r.FechaDesde, r.FechaHasta
    FROM Reportes r
    INNER JOIN Usuarios u ON u.CodigoUsuario = r.CodigoUsuario
    LEFT JOIN Proyecto p ON p.CodigoProyecto = r.CodigoProyecto
    WHERE r.CodigoReporte = @CodigoReporte;
END
GO

/* ================================================================
   MONITOREO DE PRESUPUESTO (CU-25)
   Devuelven asignado y ejecutado; el disponible, el porcentaje y la
   alerta los calcula Negocio. No incluyen proyectos ni subproyectos Inactivos.
   ================================================================ */
CREATE OR ALTER PROCEDURE Monitoreo_Proyectos
AS
BEGIN
    SELECT p.CodigoProyecto, p.Nombre AS NombreProyecto, p.Estado,
           ISNULL((SELECT SUM(pr.MontoAprobado)
                   FROM Presupuesto pr
                   WHERE pr.Estado = 'Activo'
                     AND pr.CodigoPresupuesto IN (SELECT s.CodigoPresupuesto
                                                  FROM Subproyecto s
                                                  WHERE s.CodigoProyecto = p.CodigoProyecto
                                                    AND s.Estado <> 'Inactivo'
                                                    AND s.CodigoPresupuesto IS NOT NULL)), 0) AS Aprobado,
           ISNULL((SELECT SUM(s.PresupuestoAsignado)
                   FROM Subproyecto s
                   WHERE s.CodigoProyecto = p.CodigoProyecto AND s.Estado <> 'Inactivo'), 0) AS Asignado,
           ISNULL((SELECT SUM(e.Monto)
                   FROM Egresos e
                   INNER JOIN Subproyecto s ON s.CodigoSubproyecto = e.CodigoSubproyecto
                   WHERE s.CodigoProyecto = p.CodigoProyecto AND s.Estado <> 'Inactivo'
                     AND e.Estado = 'Activo'), 0) AS Ejecutado
    FROM Proyecto p
    WHERE p.Estado <> 'Inactivo'
    ORDER BY p.Nombre;
END
GO

CREATE OR ALTER PROCEDURE Monitoreo_Subproyectos
    @CodigoProyecto INT = NULL
AS
BEGIN
    SELECT p.CodigoProyecto, p.Nombre AS NombreProyecto,
           s.CodigoSubproyecto, s.Nombre AS NombreSubproyecto, s.Estado,
           s.PresupuestoAsignado AS Asignado,
           ISNULL((SELECT SUM(e.Monto)
                   FROM Egresos e
                   WHERE e.CodigoSubproyecto = s.CodigoSubproyecto AND e.Estado = 'Activo'), 0) AS Ejecutado
    FROM Subproyecto s
    INNER JOIN Proyecto p ON p.CodigoProyecto = s.CodigoProyecto
    WHERE s.Estado <> 'Inactivo' AND p.Estado <> 'Inactivo'
      AND (@CodigoProyecto IS NULL OR s.CodigoProyecto = @CodigoProyecto)
    ORDER BY p.Nombre, s.Nombre;
END
GO

-- Regla: un proyecto no pasa a Inactivo ni a Finalizado mientras tenga subproyectos Activos.
CREATE OR ALTER PROCEDURE Proyecto_ContarSubproyectosActivos
    @CodigoProyecto INT
AS
BEGIN
    SELECT COUNT(*)
    FROM Subproyecto
    WHERE CodigoProyecto = @CodigoProyecto
      AND Estado = 'Activo';
END
GO

-- CU-23 "Eliminar" proyecto = pasarlo a 'Inactivo' (o 'Finalizado'); tambien sirve para reactivarlo.
-- No deja desactivar ni finalizar un proyecto con subproyectos Activos.
CREATE OR ALTER PROCEDURE Proyecto_CambiarEstado
    @CodigoProyecto INT,
    @Estado         VARCHAR(10)
AS
BEGIN
    IF @Estado IN ('Inactivo', 'Finalizado')
       AND EXISTS (SELECT 1
                   FROM Subproyecto
                   WHERE CodigoProyecto = @CodigoProyecto
                     AND Estado = 'Activo')
    BEGIN
        THROW 50001, 'El proyecto tiene subproyectos activos.', 1;
    END

    UPDATE Proyecto
    SET Estado = @Estado
    WHERE CodigoProyecto = @CodigoProyecto;
END
GO

/*-----Pruebas---------------
EXEC Auditoria_Listar;
EXEC Auditoria_Listar @Modulo = 'Ingresos';
EXEC Reporte_Ingresos '2026-01-01', '2026-12-31';
EXEC Reporte_Egresos '2026-01-01', '2026-12-31';
EXEC Reporte_Insertar 'Financiero', '2026-01-01', '2026-12-31', NULL, 1;  -- cambia el 1 por un usuario que exista
EXEC Reporte_Listar;
EXEC Monitoreo_Proyectos;
EXEC Monitoreo_Subproyectos;
*/
