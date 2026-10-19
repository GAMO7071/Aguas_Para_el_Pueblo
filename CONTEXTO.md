# CONTEXTO DEL PROYECTO

Archivo para que cualquier persona (o cualquier chat con Claude) entienda el proyecto sin tener que volver a explicarlo. Mantenerlo actualizado cuando cambie una decisión.

## 1. Qué es

Sistema Administrativo y Contable para **Agua para el Pueblo** (control financiero de proyectos: ingresos, egresos, presupuesto, reportes y auditoría).

- Lenguaje y tecnología: C#, WPF, SQL Server. Los cuatro proyectos de la solución usan **.NET 10.0** y se trabajan con Visual Studio 2026 (el 2022 no abre proyectos de .NET 10).
- Arquitectura por capas.
- Materia: Desarrollo de Software. Catedrática: Aracely Rodriguez.
- Universidad Católica de Honduras, campus Sagrado Corazón de Jesús.

## 2. Equipo

| Integrante | Rol |
|---|---|
| Gustavo André Moreno Oseguera | Líder. QA y verificación. También programa. |
| Jari Litman Pérez Sánchez | Base de datos, procedimientos almacenados y respaldos. |
| Jorge Daniel Sierra Barrientos | Programación |
| Lizzy Arianny Muñoz Rubí | Programación |
| Yohaly Nicolle Rodas Adriano | Programación |

## 3. Arquitectura (solución en Visual Studio)

| Proyecto | Responsabilidad |
|---|---|
| `AguasPueblo.Entidades` | Clases que representan las tablas (Usuario, Proyecto, Subproyecto, etc.). |
| `AguasPueblo.Datos` | Acceso a SQL Server. Solo llama a procedimientos almacenados. |
| `AguasPueblo.Negocio` | Reglas, permisos por rol y todos los cálculos. |
| `AguasPueblo.WPF` | Pantallas. No tiene lógica de negocio ni SQL. |

Referencias: WPF -> Negocio -> Datos -> Entidades. La interfaz nunca habla directo con la base de datos.

### Estándares de código

Los nombres van en español, sin tildes ni ñ, igual que las tablas y columnas.

| Qué | Cómo se nombra | Ejemplo |
|---|---|---|
| Clases, métodos y propiedades | PascalCase | `UsuarioNegocio`, `ObtenerPorCodigo` |
| Variables locales y parámetros | camelCase | `codigoUsuario` |
| Campos privados | `_camelCase` | `_conexion` |
| Entidades (`Entidades`) | Singular, igual que la tabla; sus propiedades se llaman igual que las columnas | `Usuario` con `CodigoUsuario`, `Email` |
| Clases de acceso a datos (`Datos`) | `<Entidad>Datos`; cada método llama a un procedimiento almacenado | `UsuarioDatos` |
| Clases de negocio (`Negocio`) | `<Entidad>Negocio` | `ProyectoNegocio` |
| Formularios (`WPF`) | `frm<Nombre>` | `frmLogin`, `frmUsuarios` |

Prefijos de los controles de las pantallas:

| Control | Prefijo | Ejemplo |
|---|---|---|
| Button | `btn` | `btnGuardar` |
| TextBox | `txt` | `txtNombre` |
| PasswordBox | `pwd` | `pwdContrasena` |
| Label / TextBlock | `lbl` | `lblTitulo` |
| ComboBox | `cmb` | `cmbPerfil` |
| RadioButton | `rb` | `rbActivo` |
| CheckBox | `chk` | `chkVerificacion` |
| DatePicker | `dtp` | `dtpFecha` |
| DataGrid | `dgv` | `dgvUsuarios` |
| ListBox / ListView | `lst` | `lstProveedores` |
| TabControl | `tab` | `tabConfiguracion` |
| GroupBox | `grp` | `grpFiltros` |
| Panel / Grid / StackPanel | `pnl` | `pnlFiltros` |
| Menu / MenuItem | `mnu` / `mni` | `mniUsuarios` |

Reglas generales:

- Los estados (`Activo`, `Inactivo`, `Finalizado`) se definen una sola vez en `Entidades` (un `enum` o constantes) y las pantallas los muestran con radio buttons; nadie los escribe a mano.
- Los textos de Accion y Modulo de la auditoría también se definen en un solo lugar (el registro de auditoría reutilizable) y los demás módulos los usan.
- La contraseña se convierte en hash BCrypt en `Negocio`, nunca en la pantalla ni en la base de datos.
- La capa de datos atrapa los errores de la base (por ejemplo, datos repetidos) y la de negocio los convierte en mensajes claros. La pantalla nunca muestra errores técnicos al usuario.
- No se escribe SQL en el código: solo se llaman procedimientos almacenados.

## 4. Base de datos

Script vigente: `BaseDeDatos/Aguas_para_el_Pueblo_v3.sql` (13 tablas). Reemplaza a la v2.

**Nombre de la base de datos: `Aguas_para_el_Pueblo2`.** Es el nombre oficial y todo el equipo debe usar exactamente ese: el script de creación, los archivos de procedimientos (`USE Aguas_para_el_Pueblo2;`) y la cadena de conexión de la capa de datos. El nombre del archivo del script (`..._v3.sql`) no es el de la base de datos.

Reglas de diseño:

- Llave primaria de cada tabla: `Codigo<Tabla>` (por ejemplo `CodigoProyecto`). Las llaves foráneas llevan el mismo nombre que la llave a la que apuntan. Los códigos los genera el sistema (autoincrementales); el usuario nunca los escribe. Excepción: `Configuracion`, cuya llave es `NombreCompania`.
- Todos los campos de estado se llaman `Estado`.
- No se guardan datos calculables ni repetidos. Los cálculos se hacen en C# (capa de negocio).
- Auditoría siempre pertenece a un usuario existente.
- Contraseñas: se guarda un **hash BCrypt** en `Usuarios.Contrasena` (VARCHAR 255). El hash se genera en la capa de negocio y nunca se guarda la contraseña en texto plano.
- Inicios de sesión: no hay tabla propia. Cada inicio de sesión exitoso se registra en `Auditoria` con Accion = "Inicio de sesión" y Modulo = "Acceso".
- Auditoría: todo módulo que registra, modifica o desactiva información (ingresos, egresos, proyectos, usuarios, inicio de sesión, etc.) guarda una fila en `Auditoria` de forma automática, llamando al registro de auditoría reutilizable (tarjeta 15). Los textos de Accion y Modulo son predeterminados y están definidos en ese registro; ningún módulo los escribe a mano. La pantalla de Configuración no se audita (solo se actualiza). Solo el Gerente consulta la auditoría (permiso de la tarjeta 22).
- Para evitar duplicados la base exige únicos: `Usuarios.Email`, `Proyecto.Nombre`, `Proveedores.RTN`, `Categoria.Nombre` y (`CodigoProyecto`, `Nombre`) en Subproyecto.
- Configuracion tiene una sola fila (se crea en el script). La aplicación nunca hace INSERT en esa tabla; solo UPDATE de la fila existente.

Tablas (13): Usuarios, Categoria, Proveedores, Presupuesto, Proyecto, Subproyecto, Subproyecto_Proveedor, Ingresos, Egresos, Reportes, Auditoria, Configuracion, Detalle_Proyecto.

Relaciones importantes:

- Un proyecto tiene varios subproyectos.
- El presupuesto se asigna al subproyecto (Subproyecto tiene `CodigoPresupuesto` y `PresupuestoAsignado`). `CodigoPresupuesto` acepta NULL porque el subproyecto se crea primero y el presupuesto se asigna después (CU-24). No puede haber `PresupuestoAsignado` mayor que 0 sin presupuesto. Que la suma de lo asignado no pase del monto aprobado se valida en la capa de negocio y en el procedimiento almacenado.
- Los proveedores se relacionan con el subproyecto (Subproyecto_Proveedor).
- Los ingresos van contra el proyecto. Los egresos van contra el subproyecto, con proveedor y categoría.
- Los reportes se pueden filtrar por código de proyecto.
- Los usuarios se asignan a proyectos mediante Detalle_Proyecto. El responsable del proyecto (`Proyecto.CodigoUsuario`) también aparece ahí: la capa de negocio lo agrega automáticamente al crear el proyecto (CU-16, tarjeta 19) y, si se cambia el responsable, el nuevo también se agrega.
- Configuracion es global (una sola fila) y su llave primaria es `NombreCompania`. Ninguna tabla la referencia.

### Mapa de relaciones

```
Usuarios ──< Proyecto >── Categoria
   │            │
   │            ├──< Subproyecto >── Presupuesto (opcional)
   │            │        │
   │            │        ├──< Subproyecto_Proveedor >── Proveedores
   │            │        └──< Egresos >── Proveedores, Categoria
   │            │
   │            ├──< Ingresos >── Categoria
   │            ├──< Reportes (CodigoProyecto opcional)
   │            └──< Auditoria (CodigoProyecto opcional)
   │
   ├──< Detalle_Proyecto >── Proyecto   (usuarios asignados a cada proyecto)
   ├──< Reportes   (quién lo generó)
   └──< Auditoria  (quién hizo la acción)

Configuracion: tabla suelta, una sola fila, sin relaciones.
```

`A ──< B` significa que A tiene muchos B.

### Flujo de inicio de sesión (CU-01)

1. El usuario escribe sus credenciales. El código de usuario no lo escribe nadie: lo genera el sistema al crear el usuario (CU-02).
2. El sistema busca al usuario en `Usuarios`, comprueba que su `Estado` sea Activo y compara la contraseña escrita con el hash guardado (BCrypt).
3. Si coincide, entra al sistema y se inserta una fila en `Auditoria`: el `CodigoUsuario` de quien entró, Accion "Inicio de sesión", Modulo "Acceso", `CodigoProyecto` vacío. La fecha y hora las pone la base de datos sola.
4. Ese historial se consulta después en la pantalla de auditoría (CU-29).

El primer usuario Administrador no viene en el script porque su contraseña debe guardarse con hash. Se crea desde C#.

### Estructura de las tablas

Formato: columna (tipo), PK = llave primaria, FK = llave foránea, `?` = acepta NULL. Todas las llaves `Codigo...` propias son INT autoincrementales, salvo donde se indica.

**Usuarios**: CodigoUsuario (PK), Nombre (VARCHAR 100), Email (VARCHAR 100, único), Perfil (Gerente, Contador o Administrador), Contrasena (VARCHAR 255, hash BCrypt), Estado (Activo o Inactivo).

**Categoria**: CodigoCategoria (PK), Nombre (VARCHAR 100, único), Tipo (Ingreso, Egreso o Proyecto), Descripcion (VARCHAR 255?), Estado (Activo o Inactivo).

**Proveedores**: CodigoProveedor (PK), Nombre (VARCHAR 100, obligatorio), RTN (VARCHAR 20, obligatorio y único), Telefono (VARCHAR 15?), Email (VARCHAR 100?), Estado (Activo o Inactivo).

**Presupuesto**: CodigoPresupuesto (PK), Fecha (DATE), Tipo (VARCHAR 30), MontoAprobado (DECIMAL 12,2, mayor o igual a 0), Motivo (VARCHAR 255?), Estado (Activo o Inactivo).

**Proyecto**: CodigoProyecto (PK), Nombre (VARCHAR 100, único), Fecha (DATE), Descripcion (VARCHAR 255?), Estado (Activo, Inactivo o Finalizado), CodigoUsuario (FK a Usuarios, es el responsable), CodigoCategoria (FK a Categoria).

**Subproyecto**: CodigoSubproyecto (PK), CodigoProyecto (FK a Proyecto; junto con Nombre es único, o sea que dentro de un proyecto no se repite el nombre del subproyecto), CodigoPresupuesto (FK a Presupuesto?, vacío hasta que se asigne presupuesto), Nombre (VARCHAR 100), Fecha (DATE), Descripcion (VARCHAR 255?), Estado (Activo, Inactivo o Finalizado), PresupuestoAsignado (DECIMAL 12,2, mayor o igual a 0, por defecto 0, monto tomado del presupuesto; solo puede ser mayor que 0 si hay CodigoPresupuesto).

**Subproyecto_Proveedor**: CodigoSubproyecto (FK a Subproyecto) y CodigoProveedor (FK a Proveedores), juntos forman la PK.

**Ingresos**: CodigoIngreso (PK), Fecha (DATE), Descripcion (VARCHAR 255?), CodigoProyecto (FK a Proyecto), CodigoCategoria (FK a Categoria), Monto (DECIMAL 12,2, mayor a 0), FormaPago (VARCHAR 30).

**Egresos**: CodigoEgreso (PK), Fecha (DATE), Descripcion (VARCHAR 255?), CodigoSubproyecto (FK a Subproyecto; el proyecto se obtiene desde el subproyecto), CodigoProveedor (FK a Proveedores), CodigoCategoria (FK a Categoria), Monto (DECIMAL 12,2, mayor a 0), FormaPago (VARCHAR 30).

**Reportes**: CodigoReporte (PK), Tipo (VARCHAR 20), FechaGeneracion (DATETIME, por defecto la fecha actual), CodigoProyecto (FK a Proyecto?, vacío si el reporte es general), CodigoUsuario (FK a Usuarios, quien lo generó).

**Auditoria**: CodigoAuditoria (PK), Fecha (DATETIME, por defecto la fecha actual), CodigoUsuario (FK a Usuarios), CodigoProyecto (FK a Proyecto?, vacío si la acción no es de un proyecto), Accion (VARCHAR 50), Modulo (VARCHAR 50). También registra los inicios de sesión.

**Configuracion**: NombreCompania (VARCHAR 100, PK), Moneda (VARCHAR 10, por defecto HNL), ZonaHoraria (VARCHAR 50), FormatoFecha (VARCHAR 20), FormatoNumero (VARCHAR 20), VerificacionDosPasos (BIT, por defecto 0). Una sola fila; solo se actualiza.

**Detalle_Proyecto**: CodigoUsuario (FK a Usuarios) y CodigoProyecto (FK a Proyecto), juntos forman la PK. Indica qué usuarios están asignados a cada proyecto.

Valores que calcula la capa de negocio:

- Presupuesto por asignar = monto aprobado - suma de lo asignado a los subproyectos.
- Por subproyecto: asignado, ejecutado (suma de sus egresos), saldo disponible y porcentaje de ejecución.
- Por proyecto: suma de sus subproyectos.
- Total por proveedor y total de egresos por categoría.
- Balance de un reporte (ingresos - egresos) para el rango de fechas elegido al generarlo.

### Procedimientos almacenados

Regla de la ingeniera: todo acceso a la base de datos desde C# se hace únicamente con procedimientos almacenados; no se escribe SQL dentro del código. Si una pantalla o un cálculo necesita un dato, se pide un procedimiento nuevo (por ejemplo, listados para los combos, las sumas para calcular el ejecutado y el saldo, o la lectura y actualización de Configuracion).

Archivos en `BaseDeDatos/`, uno por semana. Nombre de cada procedimiento: `<Tabla>_<Accion>`. Los procedimientos no validan reglas de negocio; eso lo hace la capa de negocio. Si se repite un dato único, SQL Server lanza un error con `SqlException.Number` 2627 o 2601, y la capa de datos debe atraparlo. Los INSERT devuelven el código nuevo (usar ExecuteScalar). Los UPDATE devuelven las filas cambiadas (0 = el código no existe).

**`Procedimientos_Semana1.sql`** (tarjetas 2 y 9):

| Tabla | Procedimientos |
|---|---|
| Usuarios | `Usuarios_Insertar`, `Usuarios_Modificar` (contraseña opcional), `Usuarios_CambiarEstado`, `Usuarios_Listar` (filtros: texto, perfil, estado), `Usuarios_ObtenerPorCodigo`, `Usuarios_ObtenerParaLogin` (por correo; devuelve el hash y el estado, la comparación con BCrypt la hace C#) |
| Auditoria | `Auditoria_Insertar` (usuario, acción, módulo y proyecto opcional) |
| Proveedores | `Proveedores_Insertar`, `Proveedores_Modificar`, `Proveedores_CambiarEstado`, `Proveedores_Listar` (filtros: texto, estado), `Proveedores_ObtenerPorCodigo` |
| Categoria | `Categoria_Insertar`, `Categoria_Modificar`, `Categoria_CambiarEstado`, `Categoria_Listar` (filtros: texto, tipo, estado), `Categoria_ObtenerPorCodigo` |

## 5. Perfiles de usuario

Gerente, Contador, Administrador. Los permisos se controlan en la capa de negocio.

## 6. Plan de trabajo (3 semanas: 12 oct - 1 nov 2026)

Todo el proyecto (CU-01 a CU-29) se entrega en tres semanas. Kanban con columnas Backlog, En progreso, En revisión (QA) y Hecho; máximo 2 tarjetas en progreso por persona. Una tarjeta se considera presentada cuando está en Hecho después del QA. Tablero Trello: https://trello.com/b/8qMdvsbP

**Semana 1 (12 - 18 oct): base de datos, estructura, acceso y catálogos**

| Tarjeta | Responsable |
|---|---|
| 1 Creación y verificación de la base de datos | Jari |
| 2 Procedimientos de usuarios, inicio de sesión y auditoría | Jari |
| 9 Procedimientos de proveedores y categorías | Jari |
| 3 Estructura de la solución en capas y estándares | Gustavo |
| 15 Registro de auditoría reutilizable | Gustavo |
| 4 Capa de datos: conexión a SQL Server | Daniel |
| 5 CU-01 Iniciar sesión | Daniel |
| 14 CU-15 Gestionar categorías | Daniel |
| 6 Formulario principal y menú por rol | Yohaly |
| 13 CU-14 Gestionar proveedores | Yohaly |
| 7 Plantilla de diseño y validaciones reutilizables | Lizzy |
| 11 CU-02 y CU-03 Crear y modificar usuario | Lizzy |
| 12 CU-04 y CU-05 Desactivar y consultar usuarios | Lizzy |
| QA semana 1 | Gustavo |

**Semana 2 (19 - 25 oct): proyectos, presupuesto, ingresos y egresos**

| Tarjeta | Responsable |
|---|---|
| 17 Procedimientos de proyectos y subproyectos | Jari |
| 18 Procedimientos de presupuesto | Jari |
| 24 Procedimientos de ingresos y egresos | Jari |
| 19 CU-16, CU-17, CU-22 y CU-23 Gestión de proyectos | Lizzy |
| 20 CU-18 a CU-21 Gestión de subproyectos | Daniel |
| 26 CU-10 a CU-13 Gestión de egresos | Daniel |
| 21 CU-24 Asignar presupuesto | Yohaly |
| 25 CU-06 a CU-09 Gestión de ingresos | Yohaly |
| 22 Control de permisos por rol en la capa de negocio | Gustavo |
| QA semana 2 | Gustavo |

**Semana 3 (26 oct - 1 nov): reportes, auditoría, respaldos, pruebas y entrega**

| Tarjeta | Responsable |
|---|---|
| 10 Plan de respaldos (manual y programado) | Jari |
| 30 Procedimientos de reportes y consulta de auditoría | Jari |
| 40 Respaldo final y restauración | Jari |
| 27 CU-25 Monitorear presupuesto y alertas | Lizzy |
| 32 CU-26 Generar reporte financiero | Lizzy |
| 39 Corrección de errores: módulos de Lizzy | Lizzy |
| 33 CU-27 y CU-28 Visualizar reportes y consultar historial | Yohaly |
| 38 Corrección de errores: módulos de Yohaly | Yohaly |
| 34 CU-29 Consultar auditoría | Daniel |
| 37 Corrección de errores: módulos de Daniel | Daniel |
| 28 QA integración de presupuesto y revisión de seguridad | Gustavo |
| 36 QA pruebas integrales por caso de uso | Gustavo |
| 41 QA versión final y revisión de la entrega | Gustavo |

## Pendientes

- Ejecutar el script v3 en SQL Server y comprobar que se crea sin errores.

## 7. Forma de trabajo con Git

- `main` solo contiene código revisado y funcionando. Nadie sube directo a `main`.
- Una rama por tarjeta: `CU-05-login`, `CU-14-proveedores`, etc.
- Al terminar se abre un Pull Request y Gustavo (QA) lo revisa antes de unirlo.
- La cadena de conexión real no se sube. Se sube un archivo de ejemplo (`App.config.example`) y el real queda en `.gitignore`.
- El script SQL vive en `BaseDeDatos/`. Cualquier cambio a la base de datos se hace en una versión nueva del script y se avisa al equipo.
- Los procedimientos almacenados van en archivos aparte del script de la base de datos, también en `BaseDeDatos/` (por ejemplo `Procedimientos_Semana1.sql`). Cada procedimiento se escribe con `CREATE OR ALTER PROCEDURE`, así el archivo se puede volver a ejecutar sin borrar nada.

## 8. Cómo arrancar un chat nuevo con Claude

Decir, por ejemplo: "Lee `CONTEXTO.md` y el script de `BaseDeDatos/`. Hoy toca la tarjeta 5 (CU-01 Iniciar sesión)". Claude debe seguir las reglas de las secciones 3, 4 y 7.
