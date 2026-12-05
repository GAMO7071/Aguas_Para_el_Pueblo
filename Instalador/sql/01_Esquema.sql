/* Esquema de Aguas_para_el_Pueblo2 para el instalador.
   Es Aguas_para_el_Pueblo_FINAL.sql sin la parte que crea la base de datos con rutas
   fijas (el instalador la crea con la configuracion por defecto del servidor).
   Si cambia el esquema, se vuelve a generar desde Aguas_para_el_Pueblo_FINAL.sql
   (desde la linea 'USE [Aguas_para_el_Pueblo2]' hasta el final). */
USE [Aguas_para_el_Pueblo2]
GO
/****** Object:  Table [dbo].[Auditoria]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Auditoria](
	[CodigoAuditoria] [int] IDENTITY(1,1) NOT NULL,
	[Fecha] [datetime] NOT NULL,
	[CodigoUsuario] [int] NOT NULL,
	[CodigoProyecto] [int] NULL,
	[Accion] [varchar](50) NOT NULL,
	[Modulo] [varchar](50) NOT NULL,
 CONSTRAINT [PK_Auditoria] PRIMARY KEY CLUSTERED 
(
	[CodigoAuditoria] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Categoria]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Categoria](
	[CodigoCategoria] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [varchar](100) NOT NULL,
	[Tipo] [varchar](10) NOT NULL,
	[Descripcion] [varchar](255) NULL,
	[Estado] [varchar](10) NOT NULL,
 CONSTRAINT [PK_Categoria] PRIMARY KEY CLUSTERED 
(
	[CodigoCategoria] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Categoria_Nombre] UNIQUE NONCLUSTERED 
(
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Configuracion]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Configuracion](
	[NombreCompania] [varchar](100) NOT NULL,
	[Moneda] [varchar](10) NOT NULL,
	[ZonaHoraria] [varchar](50) NOT NULL,
	[FormatoFecha] [varchar](20) NOT NULL,
	[FormatoNumero] [varchar](20) NOT NULL,
	[VerificacionDosPasos] [bit] NOT NULL,
 CONSTRAINT [PK_Configuracion] PRIMARY KEY CLUSTERED 
(
	[NombreCompania] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Detalle_Proyecto]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Detalle_Proyecto](
	[CodigoUsuario] [int] NOT NULL,
	[CodigoProyecto] [int] NOT NULL,
 CONSTRAINT [PK_Detalle_Proyecto] PRIMARY KEY CLUSTERED 
(
	[CodigoUsuario] ASC,
	[CodigoProyecto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Egresos]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Egresos](
	[CodigoEgreso] [int] IDENTITY(1,1) NOT NULL,
	[Fecha] [date] NOT NULL,
	[Descripcion] [varchar](255) NULL,
	[CodigoSubproyecto] [int] NOT NULL,
	[CodigoProveedor] [int] NOT NULL,
	[CodigoCategoria] [int] NOT NULL,
	[Monto] [decimal](12, 2) NOT NULL,
	[FormaPago] [varchar](30) NOT NULL,
	[Estado] [varchar](10) NOT NULL,
 CONSTRAINT [PK_Egresos] PRIMARY KEY CLUSTERED 
(
	[CodigoEgreso] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Ingresos]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Ingresos](
	[CodigoIngreso] [int] IDENTITY(1,1) NOT NULL,
	[Fecha] [date] NOT NULL,
	[Descripcion] [varchar](255) NULL,
	[CodigoProyecto] [int] NOT NULL,
	[CodigoCategoria] [int] NOT NULL,
	[Monto] [decimal](12, 2) NOT NULL,
	[FormaPago] [varchar](30) NOT NULL,
	[Estado] [varchar](10) NOT NULL,
 CONSTRAINT [PK_Ingresos] PRIMARY KEY CLUSTERED 
(
	[CodigoIngreso] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Presupuesto]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Presupuesto](
	[CodigoPresupuesto] [int] IDENTITY(1,1) NOT NULL,
	[Fecha] [date] NOT NULL,
	[MontoAprobado] [decimal](12, 2) NOT NULL,
	[Motivo] [varchar](255) NULL,
	[Estado] [varchar](10) NOT NULL,
	[CodigoProyecto] [int] NOT NULL,
 CONSTRAINT [PK_Presupuesto] PRIMARY KEY CLUSTERED 
(
	[CodigoPresupuesto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Presupuesto_Proyecto] UNIQUE NONCLUSTERED 
(
	[CodigoProyecto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Proveedores]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Proveedores](
	[CodigoProveedor] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [varchar](100) NOT NULL,
	[RTN] [varchar](20) NOT NULL,
	[Telefono] [varchar](15) NULL,
	[Email] [varchar](100) NULL,
	[Estado] [varchar](10) NOT NULL,
 CONSTRAINT [PK_Proveedores] PRIMARY KEY CLUSTERED 
(
	[CodigoProveedor] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Proveedores_RTN] UNIQUE NONCLUSTERED 
(
	[RTN] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Proyecto]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Proyecto](
	[CodigoProyecto] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [varchar](100) NOT NULL,
	[Fecha] [date] NOT NULL,
	[Descripcion] [varchar](255) NULL,
	[Estado] [varchar](10) NOT NULL,
	[CodigoUsuario] [int] NOT NULL,
	[CodigoCategoria] [int] NOT NULL,
 CONSTRAINT [PK_Proyecto] PRIMARY KEY CLUSTERED 
(
	[CodigoProyecto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Proyecto_Nombre] UNIQUE NONCLUSTERED 
(
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Reportes]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Reportes](
	[CodigoReporte] [int] IDENTITY(1,1) NOT NULL,
	[Tipo] [varchar](20) NOT NULL,
	[FechaGeneracion] [datetime] NOT NULL,
	[CodigoProyecto] [int] NULL,
	[CodigoUsuario] [int] NOT NULL,
	[FechaDesde] [date] NULL,
	[FechaHasta] [date] NULL,
 CONSTRAINT [PK_Reportes] PRIMARY KEY CLUSTERED 
(
	[CodigoReporte] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Subproyecto]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Subproyecto](
	[CodigoSubproyecto] [int] IDENTITY(1,1) NOT NULL,
	[CodigoProyecto] [int] NOT NULL,
	[Nombre] [varchar](100) NOT NULL,
	[Fecha] [date] NOT NULL,
	[Descripcion] [varchar](255) NULL,
	[Estado] [varchar](10) NOT NULL,
	[PresupuestoAsignado] [decimal](12, 2) NOT NULL,
 CONSTRAINT [PK_Subproyecto] PRIMARY KEY CLUSTERED 
(
	[CodigoSubproyecto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Subproyecto_Proy_Nombre] UNIQUE NONCLUSTERED 
(
	[CodigoProyecto] ASC,
	[Nombre] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Subproyecto_Proveedor]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Subproyecto_Proveedor](
	[CodigoSubproyecto] [int] NOT NULL,
	[CodigoProveedor] [int] NOT NULL,
 CONSTRAINT [PK_Subproyecto_Proveedor] PRIMARY KEY CLUSTERED 
(
	[CodigoSubproyecto] ASC,
	[CodigoProveedor] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Usuarios]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Usuarios](
	[CodigoUsuario] [int] IDENTITY(1,1) NOT NULL,
	[Nombre] [varchar](100) NOT NULL,
	[Email] [varchar](100) NOT NULL,
	[Perfil] [varchar](20) NOT NULL,
	[Contrasena] [varchar](255) NOT NULL,
	[Estado] [varchar](10) NOT NULL,
 CONSTRAINT [PK_Usuarios] PRIMARY KEY CLUSTERED 
(
	[CodigoUsuario] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Usuarios_Email] UNIQUE NONCLUSTERED 
(
	[Email] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [IX_Auditoria_Fecha]    Script Date: 23/11/2026 01:44:02 ******/
CREATE NONCLUSTERED INDEX [IX_Auditoria_Fecha] ON [dbo].[Auditoria]
(
	[Fecha] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Egresos_Subproyecto]    Script Date: 23/11/2026 01:44:02 ******/
CREATE NONCLUSTERED INDEX [IX_Egresos_Subproyecto] ON [dbo].[Egresos]
(
	[CodigoSubproyecto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_Ingresos_Proyecto]    Script Date: 23/11/2026 01:44:02 ******/
CREATE NONCLUSTERED INDEX [IX_Ingresos_Proyecto] ON [dbo].[Ingresos]
(
	[CodigoProyecto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Auditoria] ADD  CONSTRAINT [DF_Auditoria_Fecha]  DEFAULT (getdate()) FOR [Fecha]
GO
ALTER TABLE [dbo].[Categoria] ADD  CONSTRAINT [DF_Categoria_Estado]  DEFAULT ('Activo') FOR [Estado]
GO
ALTER TABLE [dbo].[Configuracion] ADD  CONSTRAINT [DF_Configuracion_Moneda]  DEFAULT ('HNL') FOR [Moneda]
GO
ALTER TABLE [dbo].[Configuracion] ADD  CONSTRAINT [DF_Configuracion_2FA]  DEFAULT ((0)) FOR [VerificacionDosPasos]
GO
ALTER TABLE [dbo].[Egresos] ADD  CONSTRAINT [DF_Egresos_Estado]  DEFAULT ('Activo') FOR [Estado]
GO
ALTER TABLE [dbo].[Ingresos] ADD  CONSTRAINT [DF_Ingresos_Estado]  DEFAULT ('Activo') FOR [Estado]
GO
ALTER TABLE [dbo].[Presupuesto] ADD  CONSTRAINT [DF_Presupuesto_Estado]  DEFAULT ('Activo') FOR [Estado]
GO
ALTER TABLE [dbo].[Proveedores] ADD  CONSTRAINT [DF_Proveedores_Estado]  DEFAULT ('Activo') FOR [Estado]
GO
ALTER TABLE [dbo].[Proyecto] ADD  CONSTRAINT [DF_Proyecto_Estado]  DEFAULT ('Activo') FOR [Estado]
GO
ALTER TABLE [dbo].[Reportes] ADD  CONSTRAINT [DF_Reportes_Fecha]  DEFAULT (getdate()) FOR [FechaGeneracion]
GO
ALTER TABLE [dbo].[Subproyecto] ADD  CONSTRAINT [DF_Subproyecto_Estado]  DEFAULT ('Activo') FOR [Estado]
GO
ALTER TABLE [dbo].[Subproyecto] ADD  CONSTRAINT [DF_Subproyecto_Asignado]  DEFAULT ((0)) FOR [PresupuestoAsignado]
GO
ALTER TABLE [dbo].[Usuarios] ADD  CONSTRAINT [DF_Usuarios_Estado]  DEFAULT ('Activo') FOR [Estado]
GO
ALTER TABLE [dbo].[Auditoria]  WITH CHECK ADD  CONSTRAINT [FK_Auditoria_Proyecto] FOREIGN KEY([CodigoProyecto])
REFERENCES [dbo].[Proyecto] ([CodigoProyecto])
GO
ALTER TABLE [dbo].[Auditoria] CHECK CONSTRAINT [FK_Auditoria_Proyecto]
GO
ALTER TABLE [dbo].[Auditoria]  WITH CHECK ADD  CONSTRAINT [FK_Auditoria_Usuarios] FOREIGN KEY([CodigoUsuario])
REFERENCES [dbo].[Usuarios] ([CodigoUsuario])
GO
ALTER TABLE [dbo].[Auditoria] CHECK CONSTRAINT [FK_Auditoria_Usuarios]
GO
ALTER TABLE [dbo].[Detalle_Proyecto]  WITH CHECK ADD  CONSTRAINT [FK_DetProy_Proyecto] FOREIGN KEY([CodigoProyecto])
REFERENCES [dbo].[Proyecto] ([CodigoProyecto])
GO
ALTER TABLE [dbo].[Detalle_Proyecto] CHECK CONSTRAINT [FK_DetProy_Proyecto]
GO
ALTER TABLE [dbo].[Detalle_Proyecto]  WITH CHECK ADD  CONSTRAINT [FK_DetProy_Usuarios] FOREIGN KEY([CodigoUsuario])
REFERENCES [dbo].[Usuarios] ([CodigoUsuario])
GO
ALTER TABLE [dbo].[Detalle_Proyecto] CHECK CONSTRAINT [FK_DetProy_Usuarios]
GO
ALTER TABLE [dbo].[Egresos]  WITH CHECK ADD  CONSTRAINT [FK_Egresos_Categoria] FOREIGN KEY([CodigoCategoria])
REFERENCES [dbo].[Categoria] ([CodigoCategoria])
GO
ALTER TABLE [dbo].[Egresos] CHECK CONSTRAINT [FK_Egresos_Categoria]
GO
ALTER TABLE [dbo].[Egresos]  WITH CHECK ADD  CONSTRAINT [FK_Egresos_Proveedores] FOREIGN KEY([CodigoProveedor])
REFERENCES [dbo].[Proveedores] ([CodigoProveedor])
GO
ALTER TABLE [dbo].[Egresos] CHECK CONSTRAINT [FK_Egresos_Proveedores]
GO
ALTER TABLE [dbo].[Egresos]  WITH CHECK ADD  CONSTRAINT [FK_Egresos_Subproyecto] FOREIGN KEY([CodigoSubproyecto])
REFERENCES [dbo].[Subproyecto] ([CodigoSubproyecto])
GO
ALTER TABLE [dbo].[Egresos] CHECK CONSTRAINT [FK_Egresos_Subproyecto]
GO
ALTER TABLE [dbo].[Ingresos]  WITH CHECK ADD  CONSTRAINT [FK_Ingresos_Categoria] FOREIGN KEY([CodigoCategoria])
REFERENCES [dbo].[Categoria] ([CodigoCategoria])
GO
ALTER TABLE [dbo].[Ingresos] CHECK CONSTRAINT [FK_Ingresos_Categoria]
GO
ALTER TABLE [dbo].[Ingresos]  WITH CHECK ADD  CONSTRAINT [FK_Ingresos_Proyecto] FOREIGN KEY([CodigoProyecto])
REFERENCES [dbo].[Proyecto] ([CodigoProyecto])
GO
ALTER TABLE [dbo].[Ingresos] CHECK CONSTRAINT [FK_Ingresos_Proyecto]
GO
ALTER TABLE [dbo].[Presupuesto]  WITH CHECK ADD  CONSTRAINT [FK_Presupuesto_Proyecto] FOREIGN KEY([CodigoProyecto])
REFERENCES [dbo].[Proyecto] ([CodigoProyecto])
GO
ALTER TABLE [dbo].[Presupuesto] CHECK CONSTRAINT [FK_Presupuesto_Proyecto]
GO
ALTER TABLE [dbo].[Proyecto]  WITH CHECK ADD  CONSTRAINT [FK_Proyecto_Categoria] FOREIGN KEY([CodigoCategoria])
REFERENCES [dbo].[Categoria] ([CodigoCategoria])
GO
ALTER TABLE [dbo].[Proyecto] CHECK CONSTRAINT [FK_Proyecto_Categoria]
GO
ALTER TABLE [dbo].[Proyecto]  WITH CHECK ADD  CONSTRAINT [FK_Proyecto_Usuarios] FOREIGN KEY([CodigoUsuario])
REFERENCES [dbo].[Usuarios] ([CodigoUsuario])
GO
ALTER TABLE [dbo].[Proyecto] CHECK CONSTRAINT [FK_Proyecto_Usuarios]
GO
ALTER TABLE [dbo].[Reportes]  WITH CHECK ADD  CONSTRAINT [FK_Reportes_Proyecto] FOREIGN KEY([CodigoProyecto])
REFERENCES [dbo].[Proyecto] ([CodigoProyecto])
GO
ALTER TABLE [dbo].[Reportes] CHECK CONSTRAINT [FK_Reportes_Proyecto]
GO
ALTER TABLE [dbo].[Reportes]  WITH CHECK ADD  CONSTRAINT [FK_Reportes_Usuarios] FOREIGN KEY([CodigoUsuario])
REFERENCES [dbo].[Usuarios] ([CodigoUsuario])
GO
ALTER TABLE [dbo].[Reportes] CHECK CONSTRAINT [FK_Reportes_Usuarios]
GO
ALTER TABLE [dbo].[Subproyecto]  WITH CHECK ADD  CONSTRAINT [FK_Subproyecto_Proyecto] FOREIGN KEY([CodigoProyecto])
REFERENCES [dbo].[Proyecto] ([CodigoProyecto])
GO
ALTER TABLE [dbo].[Subproyecto] CHECK CONSTRAINT [FK_Subproyecto_Proyecto]
GO
ALTER TABLE [dbo].[Subproyecto_Proveedor]  WITH CHECK ADD  CONSTRAINT [FK_SubProv_Proveedores] FOREIGN KEY([CodigoProveedor])
REFERENCES [dbo].[Proveedores] ([CodigoProveedor])
GO
ALTER TABLE [dbo].[Subproyecto_Proveedor] CHECK CONSTRAINT [FK_SubProv_Proveedores]
GO
ALTER TABLE [dbo].[Subproyecto_Proveedor]  WITH CHECK ADD  CONSTRAINT [FK_SubProv_Subproyecto] FOREIGN KEY([CodigoSubproyecto])
REFERENCES [dbo].[Subproyecto] ([CodigoSubproyecto])
GO
ALTER TABLE [dbo].[Subproyecto_Proveedor] CHECK CONSTRAINT [FK_SubProv_Subproyecto]
GO
ALTER TABLE [dbo].[Categoria]  WITH CHECK ADD  CONSTRAINT [CK_Categoria_Estado] CHECK  (([Estado]='Inactivo' OR [Estado]='Activo'))
GO
ALTER TABLE [dbo].[Categoria] CHECK CONSTRAINT [CK_Categoria_Estado]
GO
ALTER TABLE [dbo].[Categoria]  WITH CHECK ADD  CONSTRAINT [CK_Categoria_Tipo] CHECK  (([Tipo]='Proyecto' OR [Tipo]='Egreso' OR [Tipo]='Ingreso'))
GO
ALTER TABLE [dbo].[Categoria] CHECK CONSTRAINT [CK_Categoria_Tipo]
GO
ALTER TABLE [dbo].[Egresos]  WITH CHECK ADD  CONSTRAINT [CK_Egresos_Estado] CHECK  (([Estado]='Inactivo' OR [Estado]='Activo'))
GO
ALTER TABLE [dbo].[Egresos] CHECK CONSTRAINT [CK_Egresos_Estado]
GO
ALTER TABLE [dbo].[Egresos]  WITH CHECK ADD  CONSTRAINT [CK_Egresos_Monto] CHECK  (([Monto]>(0)))
GO
ALTER TABLE [dbo].[Egresos] CHECK CONSTRAINT [CK_Egresos_Monto]
GO
ALTER TABLE [dbo].[Ingresos]  WITH CHECK ADD  CONSTRAINT [CK_Ingresos_Estado] CHECK  (([Estado]='Inactivo' OR [Estado]='Activo'))
GO
ALTER TABLE [dbo].[Ingresos] CHECK CONSTRAINT [CK_Ingresos_Estado]
GO
ALTER TABLE [dbo].[Ingresos]  WITH CHECK ADD  CONSTRAINT [CK_Ingresos_Monto] CHECK  (([Monto]>(0)))
GO
ALTER TABLE [dbo].[Ingresos] CHECK CONSTRAINT [CK_Ingresos_Monto]
GO
ALTER TABLE [dbo].[Presupuesto]  WITH CHECK ADD  CONSTRAINT [CK_Presupuesto_Estado] CHECK  (([Estado]='Inactivo' OR [Estado]='Activo'))
GO
ALTER TABLE [dbo].[Presupuesto] CHECK CONSTRAINT [CK_Presupuesto_Estado]
GO
ALTER TABLE [dbo].[Presupuesto]  WITH CHECK ADD  CONSTRAINT [CK_Presupuesto_Monto] CHECK  (([MontoAprobado]>(0)))
GO
ALTER TABLE [dbo].[Presupuesto] CHECK CONSTRAINT [CK_Presupuesto_Monto]
GO
ALTER TABLE [dbo].[Proveedores]  WITH CHECK ADD  CONSTRAINT [CK_Proveedores_Estado] CHECK  (([Estado]='Inactivo' OR [Estado]='Activo'))
GO
ALTER TABLE [dbo].[Proveedores] CHECK CONSTRAINT [CK_Proveedores_Estado]
GO
ALTER TABLE [dbo].[Proyecto]  WITH CHECK ADD  CONSTRAINT [CK_Proyecto_Estado] CHECK  (([Estado]='Finalizado' OR [Estado]='Inactivo' OR [Estado]='Activo'))
GO
ALTER TABLE [dbo].[Proyecto] CHECK CONSTRAINT [CK_Proyecto_Estado]
GO
ALTER TABLE [dbo].[Subproyecto]  WITH CHECK ADD  CONSTRAINT [CK_Subproyecto_Asignado] CHECK  (([PresupuestoAsignado]>=(0)))
GO
ALTER TABLE [dbo].[Subproyecto] CHECK CONSTRAINT [CK_Subproyecto_Asignado]
GO
ALTER TABLE [dbo].[Subproyecto]  WITH CHECK ADD  CONSTRAINT [CK_Subproyecto_Estado] CHECK  (([Estado]='Finalizado' OR [Estado]='Inactivo' OR [Estado]='Activo'))
GO
ALTER TABLE [dbo].[Subproyecto] CHECK CONSTRAINT [CK_Subproyecto_Estado]
GO
ALTER TABLE [dbo].[Usuarios]  WITH CHECK ADD  CONSTRAINT [CK_Usuarios_Estado] CHECK  (([Estado]='Inactivo' OR [Estado]='Activo'))
GO
ALTER TABLE [dbo].[Usuarios] CHECK CONSTRAINT [CK_Usuarios_Estado]
GO
ALTER TABLE [dbo].[Usuarios]  WITH CHECK ADD  CONSTRAINT [CK_Usuarios_Perfil] CHECK  (([Perfil]='Administrador' OR [Perfil]='Contador' OR [Perfil]='Gerente'))
GO
ALTER TABLE [dbo].[Usuarios] CHECK CONSTRAINT [CK_Usuarios_Perfil]
GO
/****** Object:  StoredProcedure [dbo].[Auditoria_Insertar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* =====================================================================
   AUDITORIA
   ===================================================================== */

-- Registra una accion. La fecha la pone la base de datos.
-- Inicio de sesion: Accion = 'Inicio de sesion', Modulo = 'Acceso',
-- @CodigoProyecto = NULL. Los textos salen del registro de auditoria
-- reutilizable de la capa de negocio (tarjeta 15).
CREATE   PROCEDURE [dbo].[Auditoria_Insertar]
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
/****** Object:  StoredProcedure [dbo].[Auditoria_Listar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* ================================================================
   AUDITORIA: consulta con filtros (CU-29)
   ================================================================ */
CREATE   PROCEDURE [dbo].[Auditoria_Listar]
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
/****** Object:  StoredProcedure [dbo].[Categoria_CambiarEstado]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Desactivar o reactivar una categoria.
CREATE   PROCEDURE [dbo].[Categoria_CambiarEstado]
    @CodigoCategoria INT,
    @Estado          VARCHAR(10)
AS
BEGIN
    UPDATE Categoria
    SET Estado = @Estado
    WHERE CodigoCategoria = @CodigoCategoria;
END
GO
/****** Object:  StoredProcedure [dbo].[Categoria_Insertar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* =====================================================================
   CATEGORIA
   ===================================================================== */

CREATE   PROCEDURE [dbo].[Categoria_Insertar]
    @Nombre      VARCHAR(100),
    @Tipo        VARCHAR(10),
    @Descripcion VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Categoria (Nombre, Tipo, Descripcion)
    VALUES (@Nombre, @Tipo, @Descripcion);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS CodigoCategoria;
END
GO
/****** Object:  StoredProcedure [dbo].[Categoria_Listar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Listado y busqueda. @Texto busca dentro del nombre.
-- Para llenar el combo de una pantalla (por ejemplo, egresos):
-- Categoria_Listar @Tipo = 'Egreso', @Estado = 'Activo'.
CREATE   PROCEDURE [dbo].[Categoria_Listar]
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
/****** Object:  StoredProcedure [dbo].[Categoria_Modificar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Categoria_Modificar]
    @CodigoCategoria INT,
    @Nombre          VARCHAR(100),
    @Tipo            VARCHAR(10),
    @Descripcion     VARCHAR(255) = NULL
AS
BEGIN
    UPDATE Categoria
    SET Nombre      = @Nombre,
        Tipo        = @Tipo,
        Descripcion = @Descripcion
    WHERE CodigoCategoria = @CodigoCategoria;
END
GO
/****** Object:  StoredProcedure [dbo].[Categoria_ObtenerPorCodigo]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Categoria_ObtenerPorCodigo]
    @CodigoCategoria INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CodigoCategoria, Nombre, Tipo, Descripcion, Estado
    FROM Categoria
    WHERE CodigoCategoria = @CodigoCategoria;
END
GO
/****** Object:  StoredProcedure [dbo].[Configuracion_Actualizar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Actualiza la fila existente (incluido el nombre, que es la llave). Nunca inserta.
CREATE   PROCEDURE [dbo].[Configuracion_Actualizar]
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
/****** Object:  StoredProcedure [dbo].[Configuracion_Obtener]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/* ================================================================
   CONFIGURACION (una sola fila; solo se lee y se actualiza)
   ================================================================ */

CREATE   PROCEDURE [dbo].[Configuracion_Obtener]
AS
BEGIN
    SELECT TOP 1 NombreCompania, Moneda, ZonaHoraria, FormatoFecha, FormatoNumero, VerificacionDosPasos
    FROM Configuracion;
END
GO
/****** Object:  StoredProcedure [dbo].[Dashboard_Resumen]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[Dashboard_Resumen]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        (SELECT ISNULL(SUM(Monto), 0) FROM Ingresos WHERE Estado = 'Activo') AS TotalIngresos,
        (SELECT ISNULL(SUM(Monto), 0) FROM Egresos WHERE Estado = 'Activo') AS TotalEgresos,
        (SELECT COUNT(*) FROM Proyecto WHERE Estado = 'Activo') AS ProyectosActivos,
        (SELECT COUNT(*) FROM Subproyecto WHERE Estado = 'Activo') AS SubproyectosActivos,
        (SELECT COUNT(*) FROM Proveedores WHERE Estado = 'Activo') AS ProveedoresActivos,
        (SELECT COUNT(*) FROM Usuarios WHERE Estado = 'Activo') AS UsuariosActivos;
END
GO
/****** Object:  StoredProcedure [dbo].[Detalle_Proyecto_Agregar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* =====================================================================
   DETALLE_PROYECTO (usuarios asignados a cada proyecto)
   ===================================================================== */

-- Asigna un usuario a un proyecto. Si ya estaba asignado, no hace nada (no da error).
CREATE   PROCEDURE [dbo].[Detalle_Proyecto_Agregar]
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
/****** Object:  StoredProcedure [dbo].[Detalle_Proyecto_ListarUsuarios]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Usuarios asignados a un proyecto.
CREATE   PROCEDURE [dbo].[Detalle_Proyecto_ListarUsuarios]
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
/****** Object:  StoredProcedure [dbo].[Egreso_CambiarEstado]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Egreso_CambiarEstado]
    @CodigoEgreso INT,
    @Estado       VARCHAR(20)
AS
BEGIN
    UPDATE Egresos
    SET Estado = @Estado
    WHERE CodigoEgreso = @CodigoEgreso;
END
GO
/****** Object:  StoredProcedure [dbo].[Egreso_Insertar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* ================================================================
   EGRESOS (CU-10 a CU-13)
   El proyecto del egreso se obtiene desde su subproyecto.
   ================================================================ */

CREATE   PROCEDURE [dbo].[Egreso_Insertar]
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
/****** Object:  StoredProcedure [dbo].[Egreso_Listar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Egreso_Listar]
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
/****** Object:  StoredProcedure [dbo].[Egreso_Modificar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Egreso_Modificar]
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
/****** Object:  StoredProcedure [dbo].[Egreso_ObtenerPorCodigo]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Egreso_ObtenerPorCodigo]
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
/****** Object:  StoredProcedure [dbo].[Egreso_TotalPorSubproyecto]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Suma de los egresos Activos de un subproyecto (sirve para calcular lo ejecutado y el saldo).
-- @CodigoEgresoExcluir permite no contar el egreso que se está modificando.
CREATE   PROCEDURE [dbo].[Egreso_TotalPorSubproyecto]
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
/****** Object:  StoredProcedure [dbo].[Ingreso_CambiarEstado]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Ingreso_CambiarEstado]
    @CodigoIngreso INT,
    @Estado        VARCHAR(20)
AS
BEGIN
    UPDATE Ingresos
    SET Estado = @Estado
    WHERE CodigoIngreso = @CodigoIngreso;
END
GO
/****** Object:  StoredProcedure [dbo].[Ingreso_Insertar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/* ================================================================
   INGRESOS (CU-06 a CU-09)
   "Eliminar" un ingreso = anularlo (Estado = 'Inactivo').
   ================================================================ */

CREATE   PROCEDURE [dbo].[Ingreso_Insertar]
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
/****** Object:  StoredProcedure [dbo].[Ingreso_Listar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Ingreso_Listar]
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
/****** Object:  StoredProcedure [dbo].[Ingreso_Modificar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Ingreso_Modificar]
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
/****** Object:  StoredProcedure [dbo].[Ingreso_ObtenerPorCodigo]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Ingreso_ObtenerPorCodigo]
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
/****** Object:  StoredProcedure [dbo].[Monitoreo_Proyectos]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* ---------- 6. Monitoreo: "Aprobado" = presupuesto del proyecto ---------- */
CREATE   PROCEDURE [dbo].[Monitoreo_Proyectos]
AS
BEGIN
    SELECT p.CodigoProyecto, p.Nombre AS NombreProyecto, p.Estado,
           ISNULL((SELECT pr.MontoAprobado
                   FROM Presupuesto pr
                   WHERE pr.CodigoProyecto = p.CodigoProyecto
                     AND pr.Estado = 'Activo'), 0) AS Aprobado,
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
/****** Object:  StoredProcedure [dbo].[Monitoreo_Subproyectos]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Monitoreo_Subproyectos]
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
/****** Object:  StoredProcedure [dbo].[Presupuesto_CambiarEstado]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Desactivar o reactivar un presupuesto.
CREATE   PROCEDURE [dbo].[Presupuesto_CambiarEstado]
    @CodigoPresupuesto INT,
    @Estado            VARCHAR(10)
AS
BEGIN
    UPDATE Presupuesto
    SET Estado = @Estado
    WHERE CodigoPresupuesto = @CodigoPresupuesto;
END
GO
/****** Object:  StoredProcedure [dbo].[Presupuesto_Insertar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Presupuesto_Insertar]
    @CodigoProyecto INT,
    @Fecha          DATE,
    @MontoAprobado  DECIMAL(12,2),
    @Motivo         VARCHAR(255) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Proyecto WHERE CodigoProyecto = @CodigoProyecto)
    BEGIN
        THROW 50001, 'El proyecto indicado no existe.', 1;
    END

    INSERT INTO Presupuesto (CodigoProyecto, Fecha, MontoAprobado, Motivo)
    VALUES (@CodigoProyecto, @Fecha, @MontoAprobado, @Motivo);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS CodigoPresupuesto;
END

GO
/****** Object:  StoredProcedure [dbo].[Presupuesto_Listar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Presupuesto_Listar]
    @Texto  VARCHAR(100) = NULL,
    @Estado VARCHAR(10)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.CodigoPresupuesto, p.CodigoProyecto, pr.Nombre AS NombreProyecto,
           p.Fecha, p.MontoAprobado, p.Motivo, p.Estado,
           ISNULL((SELECT SUM(s.PresupuestoAsignado)
                   FROM Subproyecto s
                   WHERE s.CodigoProyecto = p.CodigoProyecto
                     AND s.Estado <> 'Inactivo'), 0) AS TotalAsignado
    FROM Presupuesto p
    INNER JOIN Proyecto pr ON pr.CodigoProyecto = p.CodigoProyecto
    WHERE (@Texto IS NULL OR p.Motivo LIKE '%' + @Texto + '%'
                          OR pr.Nombre LIKE '%' + @Texto + '%')
      AND (@Estado IS NULL OR p.Estado = @Estado)
    ORDER BY p.Fecha DESC, p.CodigoPresupuesto DESC;
END

GO
/****** Object:  StoredProcedure [dbo].[Presupuesto_Modificar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- No cambia el proyecto del presupuesto. No deja bajar el monto por debajo de lo ya asignado.
CREATE   PROCEDURE [dbo].[Presupuesto_Modificar]
    @CodigoPresupuesto INT,
    @Fecha             DATE,
    @MontoAprobado     DECIMAL(12,2),
    @Motivo            VARCHAR(255) = NULL
AS
BEGIN
    DECLARE @Asignado DECIMAL(12,2);

    SELECT @Asignado = ISNULL(SUM(s.PresupuestoAsignado), 0)
    FROM Subproyecto s
    INNER JOIN Presupuesto p ON p.CodigoProyecto = s.CodigoProyecto
    WHERE p.CodigoPresupuesto = @CodigoPresupuesto
      AND s.Estado <> 'Inactivo';

    IF @MontoAprobado < @Asignado
    BEGIN
        THROW 50003, 'El monto aprobado no puede ser menor que lo ya asignado a los subproyectos.', 1;
    END

    UPDATE Presupuesto
    SET Fecha         = @Fecha,
        MontoAprobado = @MontoAprobado,
        Motivo        = @Motivo
    WHERE CodigoPresupuesto = @CodigoPresupuesto;
END

GO
/****** Object:  StoredProcedure [dbo].[Presupuesto_ObtenerPorCodigo]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Presupuesto_ObtenerPorCodigo]
    @CodigoPresupuesto INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.CodigoPresupuesto, p.CodigoProyecto, pr.Nombre AS NombreProyecto,
           p.Fecha, p.MontoAprobado, p.Motivo, p.Estado,
           ISNULL((SELECT SUM(s.PresupuestoAsignado)
                   FROM Subproyecto s
                   WHERE s.CodigoProyecto = p.CodigoProyecto
                     AND s.Estado <> 'Inactivo'), 0) AS TotalAsignado
    FROM Presupuesto p
    INNER JOIN Proyecto pr ON pr.CodigoProyecto = p.CodigoProyecto
    WHERE p.CodigoPresupuesto = @CodigoPresupuesto;
END

GO
/****** Object:  StoredProcedure [dbo].[Presupuesto_ObtenerPorProyecto]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- NUEVO: el presupuesto de un proyecto (como maximo uno; Activo o Inactivo).
CREATE   PROCEDURE [dbo].[Presupuesto_ObtenerPorProyecto]
    @CodigoProyecto INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.CodigoPresupuesto, p.CodigoProyecto, pr.Nombre AS NombreProyecto,
           p.Fecha, p.MontoAprobado, p.Motivo, p.Estado,
           ISNULL((SELECT SUM(s.PresupuestoAsignado)
                   FROM Subproyecto s
                   WHERE s.CodigoProyecto = p.CodigoProyecto
                     AND s.Estado <> 'Inactivo'), 0) AS TotalAsignado
    FROM Presupuesto p
    INNER JOIN Proyecto pr ON pr.CodigoProyecto = p.CodigoProyecto
    WHERE p.CodigoProyecto = @CodigoProyecto;
END

GO
/****** Object:  StoredProcedure [dbo].[Proveedores_CambiarEstado]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Desactivar o reactivar un proveedor.
CREATE   PROCEDURE [dbo].[Proveedores_CambiarEstado]
    @CodigoProveedor INT,
    @Estado          VARCHAR(10)
AS
BEGIN
    UPDATE Proveedores
    SET Estado = @Estado
    WHERE CodigoProveedor = @CodigoProveedor;
END
GO
/****** Object:  StoredProcedure [dbo].[Proveedores_Insertar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* =====================================================================
   PROVEEDORES
   ===================================================================== */

CREATE   PROCEDURE [dbo].[Proveedores_Insertar]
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
/****** Object:  StoredProcedure [dbo].[Proveedores_Listar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Listado y busqueda. @Texto busca dentro del nombre o del RTN.
CREATE   PROCEDURE [dbo].[Proveedores_Listar]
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
/****** Object:  StoredProcedure [dbo].[Proveedores_Modificar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Proveedores_Modificar]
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
/****** Object:  StoredProcedure [dbo].[Proveedores_ObtenerPorCodigo]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Proveedores_ObtenerPorCodigo]
    @CodigoProveedor INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CodigoProveedor, Nombre, RTN, Telefono, Email, Estado
    FROM Proveedores
    WHERE CodigoProveedor = @CodigoProveedor;
END
GO
/****** Object:  StoredProcedure [dbo].[Proyecto_Balance]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/* ================================================================
   BALANCE POR PROYECTO (solo suma lo Activo; no cambia ninguna tabla)
   ================================================================ */
CREATE   PROCEDURE [dbo].[Proyecto_Balance]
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
/****** Object:  StoredProcedure [dbo].[Proyecto_CambiarEstado]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- CU-23 "Eliminar" proyecto = pasarlo a 'Inactivo' (o 'Finalizado'); tambien sirve para reactivarlo.
-- No deja desactivar ni finalizar un proyecto con subproyectos Activos.
CREATE   PROCEDURE [dbo].[Proyecto_CambiarEstado]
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
/****** Object:  StoredProcedure [dbo].[Proyecto_ContarSubproyectosActivos]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- Regla: un proyecto no pasa a Inactivo ni a Finalizado mientras tenga subproyectos Activos.
CREATE   PROCEDURE [dbo].[Proyecto_ContarSubproyectosActivos]
    @CodigoProyecto INT
AS
BEGIN
    SELECT COUNT(*)
    FROM Subproyecto
    WHERE CodigoProyecto = @CodigoProyecto
      AND Estado = 'Activo';
END
GO
/****** Object:  StoredProcedure [dbo].[Proyecto_Insertar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* =====================================================================
   PROYECTO
   ===================================================================== */

-- CU-16 Crear proyecto. @CodigoUsuario es el responsable. El estado nace 'Activo'.
CREATE   PROCEDURE [dbo].[Proyecto_Insertar]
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
/****** Object:  StoredProcedure [dbo].[Proyecto_Listar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- CU-22 Listado y busqueda. @Texto busca dentro del nombre del proyecto.
-- Trae tambien el nombre del responsable y de la categoria para mostrarlos en la lista.
CREATE   PROCEDURE [dbo].[Proyecto_Listar]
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
/****** Object:  StoredProcedure [dbo].[Proyecto_Modificar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- CU-17 Modificar proyecto. No cambia el estado (para eso esta Proyecto_CambiarEstado).
CREATE   PROCEDURE [dbo].[Proyecto_Modificar]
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
/****** Object:  StoredProcedure [dbo].[Proyecto_ObtenerPorCodigo]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- CU-22 Un proyecto por codigo (para llenar el formulario). Mismas columnas que el listado.
CREATE   PROCEDURE [dbo].[Proyecto_ObtenerPorCodigo]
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
/****** Object:  StoredProcedure [dbo].[Reporte_Egresos]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Reporte_Egresos]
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
/****** Object:  StoredProcedure [dbo].[Reporte_Ingresos]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* ================================================================
   REPORTES: datos para el reporte financiero (CU-26)
   Solo ingresos y egresos Activos. El balance lo calcula Negocio.
   ================================================================ */
CREATE   PROCEDURE [dbo].[Reporte_Ingresos]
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
/****** Object:  StoredProcedure [dbo].[Reporte_Insertar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* ================================================================
   REPORTES: historial (CU-26 guarda, CU-27 y CU-28 consultan)
   ================================================================ */
CREATE   PROCEDURE [dbo].[Reporte_Insertar]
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
/****** Object:  StoredProcedure [dbo].[Reporte_Listar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Reporte_Listar]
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
/****** Object:  StoredProcedure [dbo].[Reporte_ObtenerPorCodigo]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Reporte_ObtenerPorCodigo]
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
/****** Object:  StoredProcedure [dbo].[Subproyecto_AsignarPresupuesto]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Asigna (reemplaza) el monto de un subproyecto tomandolo del presupuesto de su proyecto.
-- La suma de lo asignado a los subproyectos no puede pasar del monto aprobado.
-- Devuelve con un SELECT las filas cambiadas (0 = el subproyecto no existe).
CREATE   PROCEDURE [dbo].[Subproyecto_AsignarPresupuesto]
    @CodigoSubproyecto INT,
    @Monto             DECIMAL(12,2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @Filas INT;
    DECLARE @CodigoProyecto INT;
    DECLARE @MontoAprobado DECIMAL(12,2);
    DECLARE @OtrosAsignados DECIMAL(12,2);
    DECLARE @Ejecutado DECIMAL(12,2);

    BEGIN TRANSACTION;

    SELECT @CodigoProyecto = CodigoProyecto
    FROM Subproyecto
    WHERE CodigoSubproyecto = @CodigoSubproyecto;

    IF @CodigoProyecto IS NULL
    BEGIN
        COMMIT TRANSACTION;
        SELECT 0 AS Filas;
        RETURN;
    END

    -- No se puede bajar el monto por debajo de lo ya gastado en egresos activos.
    SELECT @Ejecutado = ISNULL(SUM(Monto), 0)
    FROM Egresos
    WHERE CodigoSubproyecto = @CodigoSubproyecto AND Estado = 'Activo';

    IF @Monto < @Ejecutado
    BEGIN
        THROW 50005, 'El monto no puede ser menor que lo ya ejecutado en egresos.', 1;
    END

    -- Bloquea el presupuesto del proyecto hasta terminar (dos asignaciones a la vez).
    SELECT @MontoAprobado = MontoAprobado
    FROM Presupuesto WITH (UPDLOCK, HOLDLOCK)
    WHERE CodigoProyecto = @CodigoProyecto AND Estado = 'Activo';

    IF @MontoAprobado IS NULL
    BEGIN
        THROW 50001, 'El proyecto no tiene un presupuesto activo.', 1;
    END

    SELECT @OtrosAsignados = ISNULL(SUM(PresupuestoAsignado), 0)
    FROM Subproyecto
    WHERE CodigoProyecto = @CodigoProyecto
      AND CodigoSubproyecto <> @CodigoSubproyecto
      AND Estado <> 'Inactivo';

    IF @OtrosAsignados + @Monto > @MontoAprobado
    BEGIN
        THROW 50002, 'El monto asignado supera el presupuesto disponible.', 1;
    END

    UPDATE Subproyecto
    SET PresupuestoAsignado = @Monto
    WHERE CodigoSubproyecto = @CodigoSubproyecto;

    SET @Filas = @@ROWCOUNT;

    COMMIT TRANSACTION;

    SELECT @Filas AS Filas;
END

GO
/****** Object:  StoredProcedure [dbo].[Subproyecto_CambiarEstado]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- CU-21 "Eliminar" subproyecto = pasarlo a 'Inactivo' (o 'Finalizado'); tambien sirve para reactivarlo.
CREATE   PROCEDURE [dbo].[Subproyecto_CambiarEstado]
    @CodigoSubproyecto INT,
    @Estado            VARCHAR(10)
AS
BEGIN
    UPDATE Subproyecto
    SET Estado = @Estado
    WHERE CodigoSubproyecto = @CodigoSubproyecto;
END
GO
/****** Object:  StoredProcedure [dbo].[Subproyecto_Insertar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Subproyecto_Insertar]
    @CodigoProyecto INT,
    @Nombre         VARCHAR(100),
    @Fecha          DATE,
    @Descripcion    VARCHAR(255) = NULL,
    @Monto          DECIMAL(12,2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @MontoAprobado DECIMAL(12,2);
    DECLARE @Asignados DECIMAL(12,2);

    BEGIN TRANSACTION;

    -- Bloquea el presupuesto del proyecto hasta terminar (dos altas a la vez).
    SELECT @MontoAprobado = MontoAprobado
    FROM Presupuesto WITH (UPDLOCK, HOLDLOCK)
    WHERE CodigoProyecto = @CodigoProyecto AND Estado = 'Activo';

    IF @MontoAprobado IS NULL
    BEGIN
        THROW 50004, 'El proyecto no tiene un presupuesto activo.', 1;
    END

    SELECT @Asignados = ISNULL(SUM(PresupuestoAsignado), 0)
    FROM Subproyecto
    WHERE CodigoProyecto = @CodigoProyecto
      AND Estado <> 'Inactivo';

    IF @Asignados + @Monto > @MontoAprobado
    BEGIN
        THROW 50002, 'El monto asignado supera el presupuesto disponible.', 1;
    END

    INSERT INTO Subproyecto (CodigoProyecto, Nombre, Fecha, Descripcion, PresupuestoAsignado)
    VALUES (@CodigoProyecto, @Nombre, @Fecha, @Descripcion, @Monto);

    DECLARE @Codigo INT = CAST(SCOPE_IDENTITY() AS INT);

    COMMIT TRANSACTION;

    SELECT @Codigo AS CodigoSubproyecto;
END

GO
/****** Object:  StoredProcedure [dbo].[Subproyecto_Listar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Subproyecto_Listar]
    @CodigoProyecto INT          = NULL,
    @Texto          VARCHAR(100) = NULL,
    @Estado         VARCHAR(10)  = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT s.CodigoSubproyecto, s.CodigoProyecto, p.Nombre AS NombreProyecto,
           s.Nombre, s.Fecha, s.Descripcion, s.Estado, s.PresupuestoAsignado
    FROM Subproyecto s
    INNER JOIN Proyecto p ON p.CodigoProyecto = s.CodigoProyecto
    WHERE (@CodigoProyecto IS NULL OR s.CodigoProyecto = @CodigoProyecto)
      AND (@Texto  IS NULL OR s.Nombre LIKE '%' + @Texto + '%')
      AND (@Estado IS NULL OR s.Estado = @Estado)
    ORDER BY p.Nombre, s.Nombre;
END

GO
/****** Object:  StoredProcedure [dbo].[Subproyecto_Modificar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- CU-19 Modificar subproyecto. No cambia el proyecto, ni el estado, ni el presupuesto.
CREATE   PROCEDURE [dbo].[Subproyecto_Modificar]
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
/****** Object:  StoredProcedure [dbo].[Subproyecto_ObtenerPorCodigo]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Subproyecto_ObtenerPorCodigo]
    @CodigoSubproyecto INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT s.CodigoSubproyecto, s.CodigoProyecto, p.Nombre AS NombreProyecto,
           s.Nombre, s.Fecha, s.Descripcion, s.Estado, s.PresupuestoAsignado
    FROM Subproyecto s
    INNER JOIN Proyecto p ON p.CodigoProyecto = s.CodigoProyecto
    WHERE s.CodigoSubproyecto = @CodigoSubproyecto;
END

GO
/****** Object:  StoredProcedure [dbo].[Subproyecto_Proveedor_Agregar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/* ================================================================
   PROVEEDORES DE UN SUBPROYECTO (tabla Subproyecto_Proveedor)
   ================================================================ */

CREATE   PROCEDURE [dbo].[Subproyecto_Proveedor_Agregar]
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
/****** Object:  StoredProcedure [dbo].[Subproyecto_Proveedor_ContarEgresos]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Cuántos egresos Activos tiene ese proveedor en ese subproyecto.
CREATE   PROCEDURE [dbo].[Subproyecto_Proveedor_ContarEgresos]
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
/****** Object:  StoredProcedure [dbo].[Subproyecto_Proveedor_Existe]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Devuelve 1 si el proveedor ya está asignado al subproyecto y 0 si no.
CREATE   PROCEDURE [dbo].[Subproyecto_Proveedor_Existe]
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
/****** Object:  StoredProcedure [dbo].[Subproyecto_Proveedor_Listar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Subproyecto_Proveedor_Listar]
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
/****** Object:  StoredProcedure [dbo].[Subproyecto_Proveedor_Quitar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[Subproyecto_Proveedor_Quitar]
    @CodigoSubproyecto INT,
    @CodigoProveedor   INT
AS
BEGIN
    DELETE FROM Subproyecto_Proveedor
    WHERE CodigoSubproyecto = @CodigoSubproyecto
      AND CodigoProveedor = @CodigoProveedor;
END
GO
/****** Object:  StoredProcedure [dbo].[Usuarios_CambiarEstado]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- CU-04 Desactivar usuario (tambien sirve para reactivarlo).
CREATE   PROCEDURE [dbo].[Usuarios_CambiarEstado]
    @CodigoUsuario INT,
    @Estado        VARCHAR(10)
AS
BEGIN
    UPDATE Usuarios
    SET Estado = @Estado
    WHERE CodigoUsuario = @CodigoUsuario;
END
GO
/****** Object:  StoredProcedure [dbo].[Usuarios_Insertar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* =====================================================================
   USUARIOS
   ===================================================================== */

-- CU-02 Crear usuario. @Contrasena es el HASH BCrypt generado en C#.
CREATE   PROCEDURE [dbo].[Usuarios_Insertar]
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
/****** Object:  StoredProcedure [dbo].[Usuarios_Listar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- CU-05 Consultar usuarios con filtros (todos son opcionales).
-- @Texto busca dentro del nombre o del correo.
CREATE   PROCEDURE [dbo].[Usuarios_Listar]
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
/****** Object:  StoredProcedure [dbo].[Usuarios_Modificar]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- CU-03 Modificar usuario. Si @Contrasena viene NULL, la contrasena no cambia.
CREATE   PROCEDURE [dbo].[Usuarios_Modificar]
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
/****** Object:  StoredProcedure [dbo].[Usuarios_ObtenerParaLogin]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- CU-01 Iniciar sesion. Devuelve el usuario por correo, con su hash y su
-- estado (incluso si esta Inactivo, para poder avisarlo). La capa de negocio
-- compara la contrasena con BCrypt y verifica que Estado sea 'Activo'.
-- Devuelve 0 filas si el correo no existe.
CREATE   PROCEDURE [dbo].[Usuarios_ObtenerParaLogin]
    @Email VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CodigoUsuario, Nombre, Email, Perfil, Contrasena, Estado
    FROM Usuarios
    WHERE Email = @Email;
END
GO
/****** Object:  StoredProcedure [dbo].[Usuarios_ObtenerPorCodigo]    Script Date: 23/11/2026 01:44:02 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- Un usuario por codigo (para llenar el formulario de modificar).
CREATE   PROCEDURE [dbo].[Usuarios_ObtenerPorCodigo]
    @CodigoUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CodigoUsuario, Nombre, Email, Perfil, Estado
    FROM Usuarios
    WHERE CodigoUsuario = @CodigoUsuario;
END
GO
USE [master]
GO
ALTER DATABASE [Aguas_para_el_Pueblo2] SET  READ_WRITE 
GO
