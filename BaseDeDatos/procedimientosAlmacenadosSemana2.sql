/* =====================================================================
   Aguas para el Pueblo - Procedimientos almacenados, Semana 2
   Tarjeta 17: proyectos, subproyectos y Detalle_Proyecto
   (los de presupuesto, ingresos y egresos se agregan mas abajo)

   Requisito: haber ejecutado antes Aguas_para_el_Pueblo_v3.sql,
   Cambios_v4.sql y Procedimientos_Semana1.sql

   Mismas reglas del archivo de la semana 1:
   - Nombre: <Tabla>_<Accion>. CREATE OR ALTER (se puede ejecutar de nuevo).
   - No validan reglas de negocio; eso lo hace C#.
   - Los INSERT devuelven el codigo nuevo con un SELECT (ExecuteScalar).
   - Los UPDATE no usan SET NOCOUNT ON: devuelven las filas cambiadas.
   - "Eliminar" un proyecto o subproyecto = cambiar su Estado (CambiarEstado).
   ===================================================================== */

USE Aguas_para_el_Pueblo2;
GO

/* =====================================================================
   PROYECTO
   ===================================================================== */

-- CU-16 Crear proyecto. @CodigoUsuario es el responsable. El estado nace 'Activo'.
CREATE OR ALTER PROCEDURE Proyecto_Insertar
    @Nombre          VARCHAR(100),
    @Fecha           DATE,
    @Descripcion     VARCHAR(255) = NULL,
    @CodigoUsuario   INT,
    @CodigoCategoria INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Proyecto (Nombre, Fecha, Descripcion, CodigoUsuario, CodigoCategoria)
    VALUES (@Nombre, @Fecha, @Descripcion, @CodigoUsuario, @CodigoCategoria);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS CodigoProyecto;
END
GO

-- CU-17 Modificar proyecto. No cambia el estado (para eso esta Proyecto_CambiarEstado).
CREATE OR ALTER PROCEDURE Proyecto_Modificar
    @CodigoProyecto  INT,
    @Nombre          VARCHAR(100),
    @Fecha           DATE,
    @Descripcion     VARCHAR(255) = NULL,
    @CodigoUsuario   INT,
    @CodigoCategoria INT
AS
BEGIN
    UPDATE Proyecto
    SET Nombre          = @Nombre,
        Fecha           = @Fecha,
        Descripcion     = @Descripcion,
        CodigoUsuario   = @CodigoUsuario,
        CodigoCategoria = @CodigoCategoria
    WHERE CodigoProyecto = @CodigoProyecto;
END
GO

-- CU-23 "Eliminar" proyecto = pasarlo a 'Inactivo' (o 'Finalizado'); tambien sirve para reactivarlo.
CREATE OR ALTER PROCEDURE Proyecto_CambiarEstado
    @CodigoProyecto INT,
    @Estado         VARCHAR(10)
AS
BEGIN
    UPDATE Proyecto
    SET Estado = @Estado
    WHERE CodigoProyecto = @CodigoProyecto;
END
GO

-- CU-22 Listado y busqueda. @Texto busca dentro del nombre del proyecto.
-- Trae tambien el nombre del responsable y de la categoria para mostrarlos en la lista.
CREATE OR ALTER PROCEDURE Proyecto_Listar
    @Texto  VARCHAR(100) = NULL,
    @Estado VARCHAR(10)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.CodigoProyecto, p.Nombre, p.Fecha, p.Descripcion, p.Estado,
           p.CodigoUsuario, u.Nombre AS NombreResponsable,
           p.CodigoCategoria, c.Nombre AS NombreCategoria
    FROM Proyecto p
    INNER JOIN Usuarios  u ON u.CodigoUsuario   = p.CodigoUsuario
    INNER JOIN Categoria c ON c.CodigoCategoria = p.CodigoCategoria
    WHERE (@Texto  IS NULL OR p.Nombre LIKE '%' + @Texto + '%')
      AND (@Estado IS NULL OR p.Estado = @Estado)
    ORDER BY p.Nombre;
END
GO

-- CU-22 Un proyecto por codigo (para llenar el formulario). Mismas columnas que el listado.
CREATE OR ALTER PROCEDURE Proyecto_ObtenerPorCodigo
    @CodigoProyecto INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.CodigoProyecto, p.Nombre, p.Fecha, p.Descripcion, p.Estado,
           p.CodigoUsuario, u.Nombre AS NombreResponsable,
           p.CodigoCategoria, c.Nombre AS NombreCategoria
    FROM Proyecto p
    INNER JOIN Usuarios  u ON u.CodigoUsuario   = p.CodigoUsuario
    INNER JOIN Categoria c ON c.CodigoCategoria = p.CodigoCategoria
    WHERE p.CodigoProyecto = @CodigoProyecto;
END
GO

/* =====================================================================
   DETALLE_PROYECTO (usuarios asignados a cada proyecto)
   ===================================================================== */

-- Asigna un usuario a un proyecto. Si ya estaba asignado, no hace nada (no da error).
CREATE OR ALTER PROCEDURE Detalle_Proyecto_Agregar
    @CodigoUsuario  INT,
    @CodigoProyecto INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Detalle_Proyecto
                   WHERE CodigoUsuario = @CodigoUsuario AND CodigoProyecto = @CodigoProyecto)
    BEGIN
        INSERT INTO Detalle_Proyecto (CodigoUsuario, CodigoProyecto)
        VALUES (@CodigoUsuario, @CodigoProyecto);
    END
END
GO

-- Usuarios asignados a un proyecto.
CREATE OR ALTER PROCEDURE Detalle_Proyecto_ListarUsuarios
    @CodigoProyecto INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT u.CodigoUsuario, u.Nombre, u.Email, u.Perfil, u.Estado
    FROM Detalle_Proyecto d
    INNER JOIN Usuarios u ON u.CodigoUsuario = d.CodigoUsuario
    WHERE d.CodigoProyecto = @CodigoProyecto
    ORDER BY u.Nombre;
END
GO

/* =====================================================================
   SUBPROYECTO
   El presupuesto NO se asigna aqui: lo hace el modulo de presupuesto (CU-24).
   ===================================================================== */

-- CU-18 Agregar subproyecto. Nace 'Activo', sin presupuesto (PresupuestoAsignado = 0).
CREATE OR ALTER PROCEDURE Subproyecto_Insertar
    @CodigoProyecto INT,
    @Nombre         VARCHAR(100),
    @Fecha          DATE,
    @Descripcion    VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Subproyecto (CodigoProyecto, Nombre, Fecha, Descripcion)
    VALUES (@CodigoProyecto, @Nombre, @Fecha, @Descripcion);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS CodigoSubproyecto;
END
GO

-- CU-19 Modificar subproyecto. No cambia el proyecto, ni el estado, ni el presupuesto.
CREATE OR ALTER PROCEDURE Subproyecto_Modificar
    @CodigoSubproyecto INT,
    @Nombre            VARCHAR(100),
    @Fecha             DATE,
    @Descripcion       VARCHAR(255) = NULL
AS
BEGIN
    UPDATE Subproyecto
    SET Nombre      = @Nombre,
        Fecha       = @Fecha,
        Descripcion = @Descripcion
    WHERE CodigoSubproyecto = @CodigoSubproyecto;
END
GO

-- CU-21 "Eliminar" subproyecto = pasarlo a 'Inactivo' (o 'Finalizado'); tambien sirve para reactivarlo.
CREATE OR ALTER PROCEDURE Subproyecto_CambiarEstado
    @CodigoSubproyecto INT,
    @Estado            VARCHAR(10)
AS
BEGIN
    UPDATE Subproyecto
    SET Estado = @Estado
    WHERE CodigoSubproyecto = @CodigoSubproyecto;
END
GO

-- CU-20 Listado y busqueda. @CodigoProyecto filtra por proyecto (NULL = todos).
-- @Texto busca dentro del nombre del subproyecto.
CREATE OR ALTER PROCEDURE Subproyecto_Listar
    @CodigoProyecto INT          = NULL,
    @Texto          VARCHAR(100) = NULL,
    @Estado         VARCHAR(10)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT s.CodigoSubproyecto, s.CodigoProyecto, p.Nombre AS NombreProyecto,
           s.CodigoPresupuesto, s.Nombre, s.Fecha, s.Descripcion, s.Estado,
           s.PresupuestoAsignado
    FROM Subproyecto s
    INNER JOIN Proyecto p ON p.CodigoProyecto = s.CodigoProyecto
    WHERE (@CodigoProyecto IS NULL OR s.CodigoProyecto = @CodigoProyecto)
      AND (@Texto  IS NULL OR s.Nombre LIKE '%' + @Texto + '%')
      AND (@Estado IS NULL OR s.Estado = @Estado)
    ORDER BY p.Nombre, s.Nombre;
END
GO

CREATE OR ALTER PROCEDURE Subproyecto_ObtenerPorCodigo
    @CodigoSubproyecto INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT s.CodigoSubproyecto, s.CodigoProyecto, p.Nombre AS NombreProyecto,
           s.CodigoPresupuesto, s.Nombre, s.Fecha, s.Descripcion, s.Estado,
           s.PresupuestoAsignado
    FROM Subproyecto s
    INNER JOIN Proyecto p ON p.CodigoProyecto = s.CodigoProyecto
    WHERE s.CodigoSubproyecto = @CodigoSubproyecto;
END
GO

/* =====================================================================
   PRESUPUESTO (tarjeta 18)
   El monto disponible NO se guarda: Negocio lo calcula como
   MontoAprobado - TotalAsignado. Aqui solo se entrega la suma cruda.
   Cuentan los subproyectos Activos y Finalizados; los Inactivos liberan su dinero.
   ===================================================================== */

-- CU-24 Formular presupuesto. El estado nace 'Activo'.
CREATE OR ALTER PROCEDURE Presupuesto_Insertar
    @Fecha         DATE,
    @Tipo          VARCHAR(30),
    @MontoAprobado DECIMAL(12,2),
    @Motivo        VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Presupuesto (Fecha, Tipo, MontoAprobado, Motivo)
    VALUES (@Fecha, @Tipo, @MontoAprobado, @Motivo);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS CodigoPresupuesto;
END
GO

-- Modificar presupuesto. No deja bajar el monto aprobado por debajo de lo ya asignado
-- (red de seguridad; Negocio avisa antes con un mensaje claro).
CREATE OR ALTER PROCEDURE Presupuesto_Modificar
    @CodigoPresupuesto INT,
    @Fecha             DATE,
    @Tipo              VARCHAR(30),
    @MontoAprobado     DECIMAL(12,2),
    @Motivo            VARCHAR(255) = NULL
AS
BEGIN
    DECLARE @Asignado DECIMAL(12,2);

    SELECT @Asignado = ISNULL(SUM(PresupuestoAsignado), 0)
    FROM Subproyecto
    WHERE CodigoPresupuesto = @CodigoPresupuesto
      AND Estado <> 'Inactivo';

    IF @MontoAprobado < @Asignado
    BEGIN
        THROW 50003, 'El monto aprobado no puede ser menor que lo ya asignado a los subproyectos.', 1;
    END

    UPDATE Presupuesto
    SET Fecha         = @Fecha,
        Tipo          = @Tipo,
        MontoAprobado = @MontoAprobado,
        Motivo        = @Motivo
    WHERE CodigoPresupuesto = @CodigoPresupuesto;
END
GO

-- Desactivar o reactivar un presupuesto.
CREATE OR ALTER PROCEDURE Presupuesto_CambiarEstado
    @CodigoPresupuesto INT,
    @Estado            VARCHAR(10)
AS
BEGIN
    UPDATE Presupuesto
    SET Estado = @Estado
    WHERE CodigoPresupuesto = @CodigoPresupuesto;
END
GO

-- Listado y busqueda. @Texto busca dentro del motivo o del tipo.
-- TotalAsignado = suma de lo asignado a los subproyectos de ese presupuesto.
CREATE OR ALTER PROCEDURE Presupuesto_Listar
    @Texto  VARCHAR(100) = NULL,
    @Estado VARCHAR(10)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.CodigoPresupuesto, p.Fecha, p.Tipo, p.MontoAprobado, p.Motivo, p.Estado,
           ISNULL((SELECT SUM(s.PresupuestoAsignado)
                   FROM Subproyecto s
                   WHERE s.CodigoPresupuesto = p.CodigoPresupuesto
                     AND s.Estado <> 'Inactivo'), 0) AS TotalAsignado
    FROM Presupuesto p
    WHERE (@Texto  IS NULL OR p.Motivo LIKE '%' + @Texto + '%' OR p.Tipo LIKE '%' + @Texto + '%')
      AND (@Estado IS NULL OR p.Estado = @Estado)
    ORDER BY p.Fecha DESC, p.CodigoPresupuesto DESC;
END
GO

CREATE OR ALTER PROCEDURE Presupuesto_ObtenerPorCodigo
    @CodigoPresupuesto INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.CodigoPresupuesto, p.Fecha, p.Tipo, p.MontoAprobado, p.Motivo, p.Estado,
           ISNULL((SELECT SUM(s.PresupuestoAsignado)
                   FROM Subproyecto s
                   WHERE s.CodigoPresupuesto = p.CodigoPresupuesto
                     AND s.Estado <> 'Inactivo'), 0) AS TotalAsignado
    FROM Presupuesto p
    WHERE p.CodigoPresupuesto = @CodigoPresupuesto;
END
GO

/* =====================================================================
   ASIGNAR PRESUPUESTO A UN SUBPROYECTO (CU-24)
   Reemplaza la asignacion anterior del subproyecto.
   @CodigoPresupuesto = NULL quita el presupuesto (y deja el monto en 0).
   Excepcion a la regla de los UPDATE: usa transaccion y SET NOCOUNT ON, y
   devuelve con un SELECT cuantas filas cambio (leer con ExecuteScalar;
   0 = el subproyecto no existe).
   ===================================================================== */
CREATE OR ALTER PROCEDURE Subproyecto_AsignarPresupuesto
    @CodigoSubproyecto INT,
    @CodigoPresupuesto INT           = NULL,
    @Monto             DECIMAL(12,2) = 0
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Filas INT;

    BEGIN TRANSACTION;

    IF @CodigoPresupuesto IS NULL
    BEGIN
        UPDATE Subproyecto
        SET CodigoPresupuesto = NULL,
            PresupuestoAsignado = 0
        WHERE CodigoSubproyecto = @CodigoSubproyecto;

        SET @Filas = @@ROWCOUNT;
    END
    ELSE
    BEGIN
        DECLARE @MontoAprobado DECIMAL(12,2);
        DECLARE @OtrosAsignados DECIMAL(12,2);

        -- Bloquea la fila del presupuesto hasta terminar, para que dos asignaciones
        -- a la vez no se pasen del monto aprobado.
        SELECT @MontoAprobado = MontoAprobado
        FROM Presupuesto WITH (UPDLOCK, HOLDLOCK)
        WHERE CodigoPresupuesto = @CodigoPresupuesto;

        IF @MontoAprobado IS NULL
        BEGIN
            THROW 50001, 'El presupuesto indicado no existe.', 1;
        END

        SELECT @OtrosAsignados = ISNULL(SUM(PresupuestoAsignado), 0)
        FROM Subproyecto
        WHERE CodigoPresupuesto = @CodigoPresupuesto
          AND CodigoSubproyecto <> @CodigoSubproyecto
          AND Estado <> 'Inactivo';

        IF @OtrosAsignados + @Monto > @MontoAprobado
        BEGIN
            THROW 50002, 'El monto asignado supera el presupuesto disponible.', 1;
        END

        UPDATE Subproyecto
        SET CodigoPresupuesto = @CodigoPresupuesto,
            PresupuestoAsignado = @Monto
        WHERE CodigoSubproyecto = @CodigoSubproyecto;

        SET @Filas = @@ROWCOUNT;
    END

    COMMIT TRANSACTION;

    SELECT @Filas AS Filas;
END
GO

/* ================================================================
   INGRESOS (CU-06 a CU-09)
   "Eliminar" un ingreso = anularlo (Estado = 'Inactivo').
   ================================================================ */

CREATE OR ALTER PROCEDURE Ingreso_Insertar
    @Fecha            DATE,
    @Descripcion      VARCHAR(255) = NULL,
    @CodigoProyecto   INT,
    @CodigoCategoria  INT,
    @Monto            DECIMAL(12,2),
    @FormaPago        VARCHAR(30)
AS
BEGIN
    INSERT INTO Ingresos (Fecha, Descripcion, CodigoProyecto, CodigoCategoria, Monto, FormaPago)
    VALUES (@Fecha, @Descripcion, @CodigoProyecto, @CodigoCategoria, @Monto, @FormaPago);

    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO

CREATE OR ALTER PROCEDURE Ingreso_Modificar
    @CodigoIngreso    INT,
    @Fecha            DATE,
    @Descripcion      VARCHAR(255) = NULL,
    @CodigoProyecto   INT,
    @CodigoCategoria  INT,
    @Monto            DECIMAL(12,2),
    @FormaPago        VARCHAR(30)
AS
BEGIN
    UPDATE Ingresos
    SET Fecha = @Fecha,
        Descripcion = @Descripcion,
        CodigoProyecto = @CodigoProyecto,
        CodigoCategoria = @CodigoCategoria,
        Monto = @Monto,
        FormaPago = @FormaPago
    WHERE CodigoIngreso = @CodigoIngreso;
END
GO

CREATE OR ALTER PROCEDURE Ingreso_CambiarEstado
    @CodigoIngreso INT,
    @Estado        VARCHAR(20)
AS
BEGIN
    UPDATE Ingresos
    SET Estado = @Estado
    WHERE CodigoIngreso = @CodigoIngreso;
END
GO

CREATE OR ALTER PROCEDURE Ingreso_Listar
    @CodigoProyecto INT = NULL,
    @Texto          VARCHAR(100) = NULL,
    @Estado         VARCHAR(20) = NULL
AS
BEGIN
    SELECT i.CodigoIngreso, i.Fecha, i.Descripcion,
           i.CodigoProyecto, p.Nombre AS NombreProyecto,
           i.CodigoCategoria, c.Nombre AS NombreCategoria,
           i.Monto, i.FormaPago, i.Estado
    FROM Ingresos i
    INNER JOIN Proyecto p ON p.CodigoProyecto = i.CodigoProyecto
    INNER JOIN Categoria c ON c.CodigoCategoria = i.CodigoCategoria
    WHERE (@CodigoProyecto IS NULL OR i.CodigoProyecto = @CodigoProyecto)
      AND (@Estado IS NULL OR i.Estado = @Estado)
      AND (@Texto IS NULL OR @Texto = ''
           OR i.Descripcion LIKE '%' + @Texto + '%'
           OR c.Nombre LIKE '%' + @Texto + '%'
           OR p.Nombre LIKE '%' + @Texto + '%')
    ORDER BY i.Fecha DESC, i.CodigoIngreso DESC;
END
GO

CREATE OR ALTER PROCEDURE Ingreso_ObtenerPorCodigo
    @CodigoIngreso INT
AS
BEGIN
    SELECT i.CodigoIngreso, i.Fecha, i.Descripcion,
           i.CodigoProyecto, p.Nombre AS NombreProyecto,
           i.CodigoCategoria, c.Nombre AS NombreCategoria,
           i.Monto, i.FormaPago, i.Estado
    FROM Ingresos i
    INNER JOIN Proyecto p ON p.CodigoProyecto = i.CodigoProyecto
    INNER JOIN Categoria c ON c.CodigoCategoria = i.CodigoCategoria
    WHERE i.CodigoIngreso = @CodigoIngreso;
END
GO

/* ================================================================
   EGRESOS (CU-10 a CU-13)
   El proyecto del egreso se obtiene desde su subproyecto.
   ================================================================ */

CREATE OR ALTER PROCEDURE Egreso_Insertar
    @Fecha             DATE,
    @Descripcion       VARCHAR(255) = NULL,
    @CodigoSubproyecto INT,
    @CodigoProveedor   INT,
    @CodigoCategoria   INT,
    @Monto             DECIMAL(12,2),
    @FormaPago         VARCHAR(30)
AS
BEGIN
    INSERT INTO Egresos (Fecha, Descripcion, CodigoSubproyecto, CodigoProveedor, CodigoCategoria, Monto, FormaPago)
    VALUES (@Fecha, @Descripcion, @CodigoSubproyecto, @CodigoProveedor, @CodigoCategoria, @Monto, @FormaPago);

    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO

CREATE OR ALTER PROCEDURE Egreso_Modificar
    @CodigoEgreso      INT,
    @Fecha             DATE,
    @Descripcion       VARCHAR(255) = NULL,
    @CodigoSubproyecto INT,
    @CodigoProveedor   INT,
    @CodigoCategoria   INT,
    @Monto             DECIMAL(12,2),
    @FormaPago         VARCHAR(30)
AS
BEGIN
    UPDATE Egresos
    SET Fecha = @Fecha,
        Descripcion = @Descripcion,
        CodigoSubproyecto = @CodigoSubproyecto,
        CodigoProveedor = @CodigoProveedor,
        CodigoCategoria = @CodigoCategoria,
        Monto = @Monto,
        FormaPago = @FormaPago
    WHERE CodigoEgreso = @CodigoEgreso;
END
GO

CREATE OR ALTER PROCEDURE Egreso_CambiarEstado
    @CodigoEgreso INT,
    @Estado       VARCHAR(20)
AS
BEGIN
    UPDATE Egresos
    SET Estado = @Estado
    WHERE CodigoEgreso = @CodigoEgreso;
END
GO

CREATE OR ALTER PROCEDURE Egreso_Listar
    @CodigoProyecto INT = NULL,
    @Texto          VARCHAR(100) = NULL,
    @Estado         VARCHAR(20) = NULL
AS
BEGIN
    SELECT e.CodigoEgreso, e.Fecha, e.Descripcion,
           e.CodigoSubproyecto, s.Nombre AS NombreSubproyecto,
           s.CodigoProyecto, p.Nombre AS NombreProyecto,
           e.CodigoProveedor, v.Nombre AS NombreProveedor,
           e.CodigoCategoria, c.Nombre AS NombreCategoria,
           e.Monto, e.FormaPago, e.Estado
    FROM Egresos e
    INNER JOIN Subproyecto s ON s.CodigoSubproyecto = e.CodigoSubproyecto
    INNER JOIN Proyecto p ON p.CodigoProyecto = s.CodigoProyecto
    INNER JOIN Proveedores v ON v.CodigoProveedor = e.CodigoProveedor
    INNER JOIN Categoria c ON c.CodigoCategoria = e.CodigoCategoria
    WHERE (@CodigoProyecto IS NULL OR s.CodigoProyecto = @CodigoProyecto)
      AND (@Estado IS NULL OR e.Estado = @Estado)
      AND (@Texto IS NULL OR @Texto = ''
           OR e.Descripcion LIKE '%' + @Texto + '%'
           OR v.Nombre LIKE '%' + @Texto + '%'
           OR c.Nombre LIKE '%' + @Texto + '%'
           OR s.Nombre LIKE '%' + @Texto + '%')
    ORDER BY e.Fecha DESC, e.CodigoEgreso DESC;
END
GO

CREATE OR ALTER PROCEDURE Egreso_ObtenerPorCodigo
    @CodigoEgreso INT
AS
BEGIN
    SELECT e.CodigoEgreso, e.Fecha, e.Descripcion,
           e.CodigoSubproyecto, s.Nombre AS NombreSubproyecto,
           s.CodigoProyecto, p.Nombre AS NombreProyecto,
           e.CodigoProveedor, v.Nombre AS NombreProveedor,
           e.CodigoCategoria, c.Nombre AS NombreCategoria,
           e.Monto, e.FormaPago, e.Estado
    FROM Egresos e
    INNER JOIN Subproyecto s ON s.CodigoSubproyecto = e.CodigoSubproyecto
    INNER JOIN Proyecto p ON p.CodigoProyecto = s.CodigoProyecto
    INNER JOIN Proveedores v ON v.CodigoProveedor = e.CodigoProveedor
    INNER JOIN Categoria c ON c.CodigoCategoria = e.CodigoCategoria
    WHERE e.CodigoEgreso = @CodigoEgreso;
END
GO

-- Suma de los egresos Activos de un subproyecto (sirve para calcular lo ejecutado y el saldo).
-- @CodigoEgresoExcluir permite no contar el egreso que se está modificando.
CREATE OR ALTER PROCEDURE Egreso_TotalPorSubproyecto
    @CodigoSubproyecto   INT,
    @CodigoEgresoExcluir INT = NULL
AS
BEGIN
    SELECT CAST(ISNULL(SUM(Monto), 0) AS DECIMAL(12,2))
    FROM Egresos
    WHERE CodigoSubproyecto = @CodigoSubproyecto
      AND Estado = 'Activo'
      AND (@CodigoEgresoExcluir IS NULL OR CodigoEgreso <> @CodigoEgresoExcluir);
END
GO

/* ================================================================
   PROVEEDORES DE UN SUBPROYECTO (tabla Subproyecto_Proveedor)
   ================================================================ */

CREATE OR ALTER PROCEDURE Subproyecto_Proveedor_Agregar
    @CodigoSubproyecto INT,
    @CodigoProveedor   INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Subproyecto_Proveedor
                   WHERE CodigoSubproyecto = @CodigoSubproyecto
                     AND CodigoProveedor = @CodigoProveedor)
    BEGIN
        INSERT INTO Subproyecto_Proveedor (CodigoSubproyecto, CodigoProveedor)
        VALUES (@CodigoSubproyecto, @CodigoProveedor);
    END
END
GO

CREATE OR ALTER PROCEDURE Subproyecto_Proveedor_Quitar
    @CodigoSubproyecto INT,
    @CodigoProveedor   INT
AS
BEGIN
    DELETE FROM Subproyecto_Proveedor
    WHERE CodigoSubproyecto = @CodigoSubproyecto
      AND CodigoProveedor = @CodigoProveedor;
END
GO

CREATE OR ALTER PROCEDURE Subproyecto_Proveedor_Listar
    @CodigoSubproyecto INT
AS
BEGIN
    SELECT p.CodigoProveedor, p.Nombre, p.RTN, p.Telefono, p.Email, p.Estado
    FROM Subproyecto_Proveedor sp
    INNER JOIN Proveedores p ON p.CodigoProveedor = sp.CodigoProveedor
    WHERE sp.CodigoSubproyecto = @CodigoSubproyecto
    ORDER BY p.Nombre;
END
GO

-- Devuelve 1 si el proveedor ya está asignado al subproyecto y 0 si no.
CREATE OR ALTER PROCEDURE Subproyecto_Proveedor_Existe
    @CodigoSubproyecto INT,
    @CodigoProveedor   INT
AS
BEGIN
    SELECT COUNT(*)
    FROM Subproyecto_Proveedor
    WHERE CodigoSubproyecto = @CodigoSubproyecto
      AND CodigoProveedor = @CodigoProveedor;
END
GO

-- Cuántos egresos Activos tiene ese proveedor en ese subproyecto.
CREATE OR ALTER PROCEDURE Subproyecto_Proveedor_ContarEgresos
    @CodigoSubproyecto INT,
    @CodigoProveedor   INT
AS
BEGIN
    SELECT COUNT(*)
    FROM Egresos
    WHERE CodigoSubproyecto = @CodigoSubproyecto
      AND CodigoProveedor = @CodigoProveedor
      AND Estado = 'Activo';
END
GO

/* ================================================================
   CONFIGURACION (una sola fila; solo se lee y se actualiza)
   ================================================================ */

CREATE OR ALTER PROCEDURE Configuracion_Obtener
AS
BEGIN
    SELECT TOP 1 NombreCompania, Moneda, ZonaHoraria, FormatoFecha, FormatoNumero, VerificacionDosPasos
    FROM Configuracion;
END
GO

-- Actualiza la fila existente (incluido el nombre, que es la llave). Nunca inserta.
CREATE OR ALTER PROCEDURE Configuracion_Actualizar
    @NombreCompania       VARCHAR(100),
    @Moneda               VARCHAR(10),
    @ZonaHoraria          VARCHAR(50),
    @FormatoFecha         VARCHAR(20),
    @FormatoNumero        VARCHAR(20),
    @VerificacionDosPasos BIT
AS
BEGIN
    UPDATE Configuracion
    SET NombreCompania = @NombreCompania,
        Moneda = @Moneda,
        ZonaHoraria = @ZonaHoraria,
        FormatoFecha = @FormatoFecha,
        FormatoNumero = @FormatoNumero,
        VerificacionDosPasos = @VerificacionDosPasos;
END
GO

/* ================================================================
   BALANCE POR PROYECTO (solo suma lo Activo; no cambia ninguna tabla)
   ================================================================ */
CREATE OR ALTER PROCEDURE Proyecto_Balance
    @CodigoProyecto INT
AS
BEGIN
    SELECT
        (SELECT ISNULL(SUM(Monto), 0)
         FROM Ingresos
         WHERE CodigoProyecto = @CodigoProyecto AND Estado = 'Activo') AS TotalIngresos,
        (SELECT ISNULL(SUM(e.Monto), 0)
         FROM Egresos e
         INNER JOIN Subproyecto s ON s.CodigoSubproyecto = e.CodigoSubproyecto
         WHERE s.CodigoProyecto = @CodigoProyecto AND e.Estado = 'Activo') AS TotalEgresos;
END
GO

/* Pruebas (quitar los -- para probar en SSMS):
   EXEC Presupuesto_Insertar '2026-10-25', 'Transferencia', 10000, 'Presupuesto de prueba';
   EXEC Presupuesto_Listar;
   EXEC Subproyecto_AsignarPresupuesto 1, 1, 6000;     -- debe funcionar
   EXEC Presupuesto_ObtenerPorCodigo 1;                -- TotalAsignado = 6000
   EXEC Subproyecto_AsignarPresupuesto 1, 1, 12000;    -- debe dar error 50002
   EXEC Subproyecto_AsignarPresupuesto 1, NULL;        -- quita el presupuesto
   EXEC Presupuesto_Modificar 1, '2026-10-25', 'Cheque', 100, 'Motivo';  -- con algo asignado, error 50003
*/

/* =====================================================================
   PRUEBAS RAPIDAS (comentadas). Quitar los -- para probar en SSMS.
   Necesitan un usuario y una categoria de tipo 'Proyecto'.

   EXEC Categoria_Insertar 'Agua potable', 'Proyecto', 'Proyectos de agua';
   EXEC Proyecto_Insertar 'Proyecto de prueba', '2026-10-25', 'Descripcion', 1, 1;
   EXEC Detalle_Proyecto_Agregar 1, 1;
   EXEC Detalle_Proyecto_Agregar 1, 1;            -- repetido: no debe dar error
   EXEC Detalle_Proyecto_ListarUsuarios 1;
   EXEC Proyecto_Listar;
   EXEC Subproyecto_Insertar 1, 'Tuberia principal', '2026-10-25';
   EXEC Subproyecto_Listar @CodigoProyecto = 1;
   EXEC Proyecto_CambiarEstado 1, 'Inactivo';
   ===================================================================== */