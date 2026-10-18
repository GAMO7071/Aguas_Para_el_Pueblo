
CREATE DATABASE Aguas_para_el_Pueblo2;
GO

USE Aguas_para_el_Pueblo2;
GO

/* =====================================================================
   TABLAS BASE (sin dependencias)
   ===================================================================== */

CREATE TABLE Usuarios (
    CodigoUsuario INT IDENTITY(1,1) NOT NULL,
    Nombre        VARCHAR(100) NOT NULL,
    Email         VARCHAR(100) NOT NULL,
    Perfil        VARCHAR(20)  NOT NULL,
    Contrasena    VARCHAR(255) NOT NULL,   -- hash BCrypt, nunca texto plano. Lo genera la capa de negocio.
    Estado        VARCHAR(10)  NOT NULL CONSTRAINT DF_Usuarios_Estado DEFAULT 'Activo',
    CONSTRAINT PK_Usuarios        PRIMARY KEY (CodigoUsuario),
    CONSTRAINT UQ_Usuarios_Email  UNIQUE (Email),
    CONSTRAINT CK_Usuarios_Perfil CHECK (Perfil IN ('Gerente', 'Contador', 'Administrador')),
    CONSTRAINT CK_Usuarios_Estado CHECK (Estado IN ('Activo', 'Inactivo'))
);
GO

CREATE TABLE Categoria (
    CodigoCategoria INT IDENTITY(1,1) NOT NULL,
    Nombre          VARCHAR(100) NOT NULL,
    Tipo            VARCHAR(10)  NOT NULL,
    Descripcion     VARCHAR(255) NULL,
    Estado          VARCHAR(10)  NOT NULL CONSTRAINT DF_Categoria_Estado DEFAULT 'Activo',
    CONSTRAINT PK_Categoria        PRIMARY KEY (CodigoCategoria),
    CONSTRAINT UQ_Categoria_Nombre UNIQUE (Nombre),
    CONSTRAINT CK_Categoria_Tipo   CHECK (Tipo IN ('Ingreso', 'Egreso', 'Proyecto')),
    CONSTRAINT CK_Categoria_Estado CHECK (Estado IN ('Activo', 'Inactivo'))
);
GO

CREATE TABLE Proveedores (
    CodigoProveedor INT IDENTITY(1,1) NOT NULL,
    Nombre          VARCHAR(100) NOT NULL,
    RTN             VARCHAR(20)  NOT NULL,   -- obligatorio y unico: evita registrar dos veces al mismo proveedor
    Telefono        VARCHAR(15)  NULL,
    Email           VARCHAR(100) NULL,
    Estado          VARCHAR(10)  NOT NULL CONSTRAINT DF_Proveedores_Estado DEFAULT 'Activo',
    CONSTRAINT PK_Proveedores        PRIMARY KEY (CodigoProveedor),
    CONSTRAINT UQ_Proveedores_RTN    UNIQUE (RTN),
    CONSTRAINT CK_Proveedores_Estado CHECK (Estado IN ('Activo', 'Inactivo'))
);
GO

CREATE TABLE Presupuesto (
    CodigoPresupuesto INT IDENTITY(1,1) NOT NULL,
    Fecha             DATE          NOT NULL,
    Tipo              VARCHAR(30)   NOT NULL,
    MontoAprobado     DECIMAL(12,2) NOT NULL,
    Motivo            VARCHAR(255)  NULL,
    Estado            VARCHAR(10)   NOT NULL CONSTRAINT DF_Presupuesto_Estado DEFAULT 'Activo',
    CONSTRAINT PK_Presupuesto        PRIMARY KEY (CodigoPresupuesto),
    CONSTRAINT CK_Presupuesto_Monto  CHECK (MontoAprobado >= 0),
    CONSTRAINT CK_Presupuesto_Estado CHECK (Estado IN ('Activo', 'Inactivo'))
);
GO

/* Configuracion global: UNA sola fila. Ninguna tabla la referencia.
   La aplicacion solo hace UPDATE de la fila existente (incluido el nombre);
   nunca INSERT. La fila inicial se crea al final de este script. */
CREATE TABLE Configuracion (
    NombreCompania       VARCHAR(100) NOT NULL,
    Moneda               VARCHAR(10)  NOT NULL CONSTRAINT DF_Configuracion_Moneda DEFAULT 'HNL',
    ZonaHoraria          VARCHAR(50)  NOT NULL,
    FormatoFecha         VARCHAR(20)  NOT NULL,
    FormatoNumero        VARCHAR(20)  NOT NULL,
    VerificacionDosPasos BIT          NOT NULL CONSTRAINT DF_Configuracion_2FA DEFAULT 0,
    CONSTRAINT PK_Configuracion PRIMARY KEY (NombreCompania)
);
GO

/* =====================================================================
   TABLAS CON DEPENDENCIAS
   ===================================================================== */

CREATE TABLE Proyecto (
    CodigoProyecto  INT IDENTITY(1,1) NOT NULL,
    Nombre          VARCHAR(100) NOT NULL,
    Fecha           DATE         NOT NULL,
    Descripcion     VARCHAR(255) NULL,
    Estado          VARCHAR(10)  NOT NULL CONSTRAINT DF_Proyecto_Estado DEFAULT 'Activo',
    CodigoUsuario   INT          NOT NULL,   -- responsable del proyecto
    CodigoCategoria INT          NOT NULL,
    CONSTRAINT PK_Proyecto           PRIMARY KEY (CodigoProyecto),
    CONSTRAINT UQ_Proyecto_Nombre    UNIQUE (Nombre),
    CONSTRAINT CK_Proyecto_Estado    CHECK (Estado IN ('Activo', 'Inactivo', 'Finalizado')),
    CONSTRAINT FK_Proyecto_Usuarios  FOREIGN KEY (CodigoUsuario)   REFERENCES Usuarios (CodigoUsuario),
    CONSTRAINT FK_Proyecto_Categoria FOREIGN KEY (CodigoCategoria) REFERENCES Categoria (CodigoCategoria)
);
GO

CREATE TABLE Subproyecto (
    CodigoSubproyecto   INT IDENTITY(1,1) NOT NULL,
    CodigoProyecto      INT           NOT NULL,
    CodigoPresupuesto   INT           NULL,   -- NULL hasta que se asigne presupuesto (CU-24)
    Nombre              VARCHAR(100)  NOT NULL,
    Fecha               DATE          NOT NULL,
    Descripcion         VARCHAR(255)  NULL,
    Estado              VARCHAR(10)   NOT NULL CONSTRAINT DF_Subproyecto_Estado DEFAULT 'Activo',
    PresupuestoAsignado DECIMAL(12,2) NOT NULL CONSTRAINT DF_Subproyecto_Asignado DEFAULT 0,
    CONSTRAINT PK_Subproyecto            PRIMARY KEY (CodigoSubproyecto),
    -- Dentro de un mismo proyecto no se repite el nombre del subproyecto
    -- (en proyectos distintos si puede repetirse).
    CONSTRAINT UQ_Subproyecto_Proy_Nombre UNIQUE (CodigoProyecto, Nombre),
    CONSTRAINT CK_Subproyecto_Estado     CHECK (Estado IN ('Activo', 'Inactivo', 'Finalizado')),
    CONSTRAINT CK_Subproyecto_Asignado   CHECK (PresupuestoAsignado >= 0),
    -- No puede haber monto asignado si no hay presupuesto de donde salga
    CONSTRAINT CK_Subproyecto_ConPresup  CHECK (CodigoPresupuesto IS NOT NULL OR PresupuestoAsignado = 0),
    CONSTRAINT FK_Subproyecto_Proyecto   FOREIGN KEY (CodigoProyecto)    REFERENCES Proyecto (CodigoProyecto),
    CONSTRAINT FK_Subproyecto_Presupuesto FOREIGN KEY (CodigoPresupuesto) REFERENCES Presupuesto (CodigoPresupuesto)
);
GO

CREATE TABLE Subproyecto_Proveedor (
    CodigoSubproyecto INT NOT NULL,
    CodigoProveedor   INT NOT NULL,
    CONSTRAINT PK_Subproyecto_Proveedor PRIMARY KEY (CodigoSubproyecto, CodigoProveedor),
    CONSTRAINT FK_SubProv_Subproyecto   FOREIGN KEY (CodigoSubproyecto) REFERENCES Subproyecto (CodigoSubproyecto),
    CONSTRAINT FK_SubProv_Proveedores   FOREIGN KEY (CodigoProveedor)   REFERENCES Proveedores (CodigoProveedor)
);
GO

CREATE TABLE Ingresos (
    CodigoIngreso   INT IDENTITY(1,1) NOT NULL,
    Fecha           DATE          NOT NULL,
    Descripcion     VARCHAR(255)  NULL,
    CodigoProyecto  INT           NOT NULL,
    CodigoCategoria INT           NOT NULL,
    Monto           DECIMAL(12,2) NOT NULL,
    FormaPago       VARCHAR(30)   NOT NULL,
    CONSTRAINT PK_Ingresos           PRIMARY KEY (CodigoIngreso),
    CONSTRAINT CK_Ingresos_Monto     CHECK (Monto > 0),
    CONSTRAINT FK_Ingresos_Proyecto  FOREIGN KEY (CodigoProyecto)  REFERENCES Proyecto (CodigoProyecto),
    CONSTRAINT FK_Ingresos_Categoria FOREIGN KEY (CodigoCategoria) REFERENCES Categoria (CodigoCategoria)
);
GO

CREATE TABLE Egresos (
    CodigoEgreso      INT IDENTITY(1,1) NOT NULL,
    Fecha             DATE          NOT NULL,
    Descripcion       VARCHAR(255)  NULL,
    CodigoSubproyecto INT           NOT NULL,   -- el proyecto se obtiene desde el subproyecto
    CodigoProveedor   INT           NOT NULL,
    CodigoCategoria   INT           NOT NULL,
    Monto             DECIMAL(12,2) NOT NULL,
    FormaPago         VARCHAR(30)   NOT NULL,
    CONSTRAINT PK_Egresos             PRIMARY KEY (CodigoEgreso),
    CONSTRAINT CK_Egresos_Monto       CHECK (Monto > 0),
    CONSTRAINT FK_Egresos_Subproyecto FOREIGN KEY (CodigoSubproyecto) REFERENCES Subproyecto (CodigoSubproyecto),
    CONSTRAINT FK_Egresos_Proveedores FOREIGN KEY (CodigoProveedor)   REFERENCES Proveedores (CodigoProveedor),
    CONSTRAINT FK_Egresos_Categoria   FOREIGN KEY (CodigoCategoria)   REFERENCES Categoria (CodigoCategoria)
);
GO

CREATE TABLE Reportes (
    CodigoReporte   INT IDENTITY(1,1) NOT NULL,
    Tipo            VARCHAR(20) NOT NULL,
    FechaGeneracion DATETIME    NOT NULL CONSTRAINT DF_Reportes_Fecha DEFAULT GETDATE(),
    CodigoProyecto  INT         NULL,       -- NULL si el reporte es general
    CodigoUsuario   INT         NOT NULL,   -- quien lo genero
    CONSTRAINT PK_Reportes          PRIMARY KEY (CodigoReporte),
    CONSTRAINT FK_Reportes_Proyecto FOREIGN KEY (CodigoProyecto) REFERENCES Proyecto (CodigoProyecto),
    CONSTRAINT FK_Reportes_Usuarios FOREIGN KEY (CodigoUsuario)  REFERENCES Usuarios (CodigoUsuario)
);
GO

CREATE TABLE Auditoria (
    CodigoAuditoria INT IDENTITY(1,1) NOT NULL,
    Fecha           DATETIME    NOT NULL CONSTRAINT DF_Auditoria_Fecha DEFAULT GETDATE(),
    CodigoUsuario   INT         NOT NULL,
    CodigoProyecto  INT         NULL,       -- NULL si la accion no es de un proyecto
    Accion          VARCHAR(50) NOT NULL,
    Modulo          VARCHAR(50) NOT NULL,
    CONSTRAINT PK_Auditoria          PRIMARY KEY (CodigoAuditoria),
    CONSTRAINT FK_Auditoria_Usuarios FOREIGN KEY (CodigoUsuario)  REFERENCES Usuarios (CodigoUsuario),
    CONSTRAINT FK_Auditoria_Proyecto FOREIGN KEY (CodigoProyecto) REFERENCES Proyecto (CodigoProyecto)
);
GO

CREATE TABLE Detalle_Proyecto (
    CodigoUsuario  INT NOT NULL,
    CodigoProyecto INT NOT NULL,
    CONSTRAINT PK_Detalle_Proyecto  PRIMARY KEY (CodigoUsuario, CodigoProyecto),
    CONSTRAINT FK_DetProy_Usuarios  FOREIGN KEY (CodigoUsuario)  REFERENCES Usuarios (CodigoUsuario),
    CONSTRAINT FK_DetProy_Proyecto  FOREIGN KEY (CodigoProyecto) REFERENCES Proyecto (CodigoProyecto)
);
GO

/* =====================================================================
   INDICES (consultas frecuentes: sumas por subproyecto/proyecto, historial)
   ===================================================================== */
CREATE INDEX IX_Egresos_Subproyecto   ON Egresos (CodigoSubproyecto);
CREATE INDEX IX_Ingresos_Proyecto     ON Ingresos (CodigoProyecto);
CREATE INDEX IX_Auditoria_Fecha       ON Auditoria (Fecha);
GO

/* =====================================================================
   DATOS INICIALES
   Fila unica de Configuracion (valores editables desde la pantalla).
   El primer usuario Administrador NO se crea aqui porque la contrasena
   debe guardarse con hash generado desde C#.
   ===================================================================== */
INSERT INTO Configuracion
    (NombreCompania, Moneda, ZonaHoraria, FormatoFecha, FormatoNumero, VerificacionDosPasos)
VALUES
    ('Agua para el Pueblo', 'HNL', 'Central America Standard Time', 'dd/MM/yyyy', '#,##0.00', 0);
GO

