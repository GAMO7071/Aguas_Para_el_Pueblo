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