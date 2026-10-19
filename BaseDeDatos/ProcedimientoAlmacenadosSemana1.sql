/* =====================================================================
   Aguas para el Pueblo - Procedimientos almacenados, Semana 1
   Tarjeta 2: usuarios, inicio de sesion y auditoria
   Tarjeta 9: proveedores y categorias

   Requisito: haber ejecutado antes Aguas_para_el_Pueblo_v3.sql

   Reglas de este archivo
   - Nombre: <Tabla>_<Accion>  (Usuarios_Insertar, Proveedores_Listar, ...).
   - CREATE OR ALTER: el archivo se puede ejecutar de nuevo sin borrar nada.
   - Los procedimientos no validan reglas de negocio; eso se hace en la
     capa de negocio (C#). La base solo rechaza lo que rompe sus reglas.
   - Si se intenta repetir un dato unico (correo, RTN, nombre de categoria),
     SQL Server lanza un error con SqlException.Number = 2627 o 2601.
     La capa de datos debe atraparlo y mostrar un mensaje claro.
   - Los INSERT devuelven el codigo nuevo con un SELECT (usar ExecuteScalar).
   - Los UPDATE no usan SET NOCOUNT ON: ExecuteNonQuery devuelve cuantas
     filas se cambiaron (0 = el codigo no existe).
   - Ningun SELECT de usuarios devuelve la contrasena, excepto
     Usuarios_ObtenerParaLogin, que devuelve el hash para que C# lo compare.
   ===================================================================== */

USE Aguas_para_el_Pueblo2;
GO

/* =====================================================================
   USUARIOS
   ===================================================================== */

-- CU-02 Crear usuario. @Contrasena es el HASH BCrypt generado en C#.
CREATE OR ALTER PROCEDURE Usuarios_Insertar
    @Nombre     VARCHAR(100),
    @Email      VARCHAR(100),
    @Perfil     VARCHAR(20),
    @Contrasena VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Usuarios (Nombre, Email, Perfil, Contrasena)
    VALUES (@Nombre, @Email, @Perfil, @Contrasena);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS CodigoUsuario;
END
GO

-- CU-03 Modificar usuario. Si @Contrasena viene NULL, la contrasena no cambia.
CREATE OR ALTER PROCEDURE Usuarios_Modificar
    @CodigoUsuario INT,
    @Nombre        VARCHAR(100),
    @Email         VARCHAR(100),
    @Perfil        VARCHAR(20),
    @Contrasena    VARCHAR(255) = NULL
AS
BEGIN
    UPDATE Usuarios
    SET Nombre     = @Nombre,
        Email      = @Email,
        Perfil     = @Perfil,
        Contrasena = ISNULL(@Contrasena, Contrasena)
    WHERE CodigoUsuario = @CodigoUsuario;
END
GO

-- CU-04 Desactivar usuario (tambien sirve para reactivarlo).
CREATE OR ALTER PROCEDURE Usuarios_CambiarEstado
    @CodigoUsuario INT,
    @Estado        VARCHAR(10)
AS
BEGIN
    UPDATE Usuarios
    SET Estado = @Estado
    WHERE CodigoUsuario = @CodigoUsuario;
END
GO

-- CU-05 Consultar usuarios con filtros (todos son opcionales).
-- @Texto busca dentro del nombre o del correo.
CREATE OR ALTER PROCEDURE Usuarios_Listar
    @Texto  VARCHAR(100) = NULL,
    @Perfil VARCHAR(20)  = NULL,
    @Estado VARCHAR(10)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CodigoUsuario, Nombre, Email, Perfil, Estado
    FROM Usuarios
    WHERE (@Texto  IS NULL OR Nombre LIKE '%' + @Texto + '%' OR Email LIKE '%' + @Texto + '%')
      AND (@Perfil IS NULL OR Perfil = @Perfil)
      AND (@Estado IS NULL OR Estado = @Estado)
    ORDER BY Nombre;
END
GO

-- Un usuario por codigo (para llenar el formulario de modificar).
CREATE OR ALTER PROCEDURE Usuarios_ObtenerPorCodigo
    @CodigoUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CodigoUsuario, Nombre, Email, Perfil, Estado
    FROM Usuarios
    WHERE CodigoUsuario = @CodigoUsuario;
END
GO

-- CU-01 Iniciar sesion. Devuelve el usuario por correo, con su hash y su
-- estado (incluso si esta Inactivo, para poder avisarlo). La capa de negocio
-- compara la contrasena con BCrypt y verifica que Estado sea 'Activo'.
-- Devuelve 0 filas si el correo no existe.
CREATE OR ALTER PROCEDURE Usuarios_ObtenerParaLogin
    @Email VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CodigoUsuario, Nombre, Email, Perfil, Contrasena, Estado
    FROM Usuarios
    WHERE Email = @Email;
END
GO

/* =====================================================================
   AUDITORIA
   ===================================================================== */

-- Registra una accion. La fecha la pone la base de datos.
-- Inicio de sesion: Accion = 'Inicio de sesion', Modulo = 'Acceso',
-- @CodigoProyecto = NULL. Los textos salen del registro de auditoria
-- reutilizable de la capa de negocio (tarjeta 15).
CREATE OR ALTER PROCEDURE Auditoria_Insertar
    @CodigoUsuario  INT,
    @Accion         VARCHAR(50),
    @Modulo         VARCHAR(50),
    @CodigoProyecto INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Auditoria (CodigoUsuario, CodigoProyecto, Accion, Modulo)
    VALUES (@CodigoUsuario, @CodigoProyecto, @Accion, @Modulo);
END
GO

/* =====================================================================
   PROVEEDORES
   ===================================================================== */

CREATE OR ALTER PROCEDURE Proveedores_Insertar
    @Nombre   VARCHAR(100),
    @RTN      VARCHAR(20),
    @Telefono VARCHAR(15)  = NULL,
    @Email    VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Proveedores (Nombre, RTN, Telefono, Email)
    VALUES (@Nombre, @RTN, @Telefono, @Email);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS CodigoProveedor;
END
GO

CREATE OR ALTER PROCEDURE Proveedores_Modificar
    @CodigoProveedor INT,
    @Nombre          VARCHAR(100),
    @RTN             VARCHAR(20),
    @Telefono        VARCHAR(15)  = NULL,
    @Email           VARCHAR(100) = NULL
AS
BEGIN
    UPDATE Proveedores
    SET Nombre   = @Nombre,
        RTN      = @RTN,
        Telefono = @Telefono,
        Email    = @Email
    WHERE CodigoProveedor = @CodigoProveedor;
END
GO

-- Desactivar o reactivar un proveedor.
CREATE OR ALTER PROCEDURE Proveedores_CambiarEstado
    @CodigoProveedor INT,
    @Estado          VARCHAR(10)
AS
BEGIN
    UPDATE Proveedores
    SET Estado = @Estado
    WHERE CodigoProveedor = @CodigoProveedor;
END
GO

-- Listado y busqueda. @Texto busca dentro del nombre o del RTN.
CREATE OR ALTER PROCEDURE Proveedores_Listar
    @Texto  VARCHAR(100) = NULL,
    @Estado VARCHAR(10)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CodigoProveedor, Nombre, RTN, Telefono, Email, Estado
    FROM Proveedores
    WHERE (@Texto  IS NULL OR Nombre LIKE '%' + @Texto + '%' OR RTN LIKE '%' + @Texto + '%')
      AND (@Estado IS NULL OR Estado = @Estado)
    ORDER BY Nombre;
END
GO

CREATE OR ALTER PROCEDURE Proveedores_ObtenerPorCodigo
    @CodigoProveedor INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CodigoProveedor, Nombre, RTN, Telefono, Email, Estado
    FROM Proveedores
    WHERE CodigoProveedor = @CodigoProveedor;
END
GO

/* =====================================================================
   CATEGORIA
   ===================================================================== */

CREATE OR ALTER PROCEDURE Categoria_Insertar
    @Nombre      VARCHAR(100),
    @Tipo        VARCHAR(10),
    @Descripcion VARCHAR(255) = NULL,
    @Estado      VARCHAR(20) = 'Activo'
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Categoria (Nombre, Tipo, Descripcion, Estado)
    VALUES (@Nombre, @Tipo, @Descripcion, @Estado);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS CodigoCategoria;
END
GO

CREATE OR ALTER PROCEDURE Categoria_Modificar
    @CodigoCategoria INT,
    @Nombre          VARCHAR(100),
    @Tipo            VARCHAR(10),
    @Descripcion     VARCHAR(255) = NULL,
    @Estado          VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Categoria
    SET Nombre = @Nombre,
        Tipo = @Tipo,
        Descripcion = @Descripcion,
        Estado = @Estado
    WHERE CodigoCategoria = @CodigoCategoria;
END
GO

-- Desactivar o reactivar una categoria.
CREATE OR ALTER PROCEDURE Categoria_CambiarEstado
    @CodigoCategoria INT,
    @Estado          VARCHAR(10)
AS
BEGIN
    UPDATE Categoria
    SET Estado = @Estado
    WHERE CodigoCategoria = @CodigoCategoria;
END
GO

-- Listado y busqueda. @Texto busca dentro del nombre.
-- Para llenar el combo de una pantalla (por ejemplo, egresos):
-- Categoria_Listar @Tipo = 'Egreso', @Estado = 'Activo'.
CREATE OR ALTER PROCEDURE Categoria_Listar
    @Texto  VARCHAR(100) = NULL,
    @Tipo   VARCHAR(10)  = NULL,
    @Estado VARCHAR(10)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CodigoCategoria, Nombre, Tipo, Descripcion, Estado
    FROM Categoria
    WHERE (@Texto  IS NULL OR Nombre LIKE '%' + @Texto + '%')
      AND (@Tipo   IS NULL OR Tipo = @Tipo)
      AND (@Estado IS NULL OR Estado = @Estado)
    ORDER BY Nombre;
END
GO

CREATE OR ALTER PROCEDURE Categoria_ObtenerPorCodigo
    @CodigoCategoria INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CodigoCategoria, Nombre, Tipo, Descripcion, Estado
    FROM Categoria
    WHERE CodigoCategoria = @CodigoCategoria;
END
GO

/* =====================================================================
   PRUEBAS RAPIDAS (comentadas). Quitar los -- para probar en SSMS.
   El hash de ejemplo no es real: una contrasena real se hashea en C#.

   EXEC Usuarios_Insertar 'Ana Lopez', 'ana@ejemplo.com', 'Administrador', '$2a$11$HASH_DE_EJEMPLO';
   EXEC Usuarios_Listar;
   EXEC Usuarios_ObtenerParaLogin 'ana@ejemplo.com';
   EXEC Auditoria_Insertar @CodigoUsuario = 1, @Accion = 'Inicio de sesion', @Modulo = 'Acceso';

   EXEC Proveedores_Insertar 'Ferreteria Central', '08011990123456', '22223333', 'ventas@ferreteria.com';
   EXEC Proveedores_Listar @Texto = 'Ferre';

   EXEC Categoria_Insertar 'Materiales', 'Egreso', 'Compra de materiales de obra';
   EXEC Categoria_Listar @Tipo = 'Egreso', @Estado = 'Activo';
   ===================================================================== */
