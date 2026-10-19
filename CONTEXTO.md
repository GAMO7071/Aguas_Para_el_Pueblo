# CONTEXTO DEL PROYECTO

Archivo para que cualquier persona (o cualquier chat con Claude) entienda el proyecto sin tener que volver a explicarlo. Mantenerlo actualizado cuando cambie una decisión.

**Última actualización: 18 de octubre de 2026.** Ya está programado y unido a `main` el inicio de sesión (CU-01) de punta a punta. Para saber qué hay hecho y qué falta, ver la sección 9. Si eres Claude, lee también la sección 11.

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

### Código existente en `main` (al 18 oct 2026)

Ya está programado y probado el inicio de sesión (CU-01) de punta a punta. Sirve de modelo para todos los módulos. Namespaces: `AguasPueblo.Entidades`, `AguasPueblo.Datos`, `AguasPueblo.Negocio`, `AguasPueblo.WPF`. Se usan namespaces de ámbito de archivo (`namespace AguasPueblo.Datos;`), una clase por archivo y solo los `using` necesarios.

| Proyecto | Archivo | Qué hace |
|---|---|---|
| Entidades | `Estados.cs` | Constantes `Activo`, `Inactivo`, `Finalizado`. Único lugar donde se escriben. |
| Entidades | `Perfiles.cs` | Constantes `Gerente`, `Contador`, `Administrador`. |
| Entidades | `Usuario.cs` | `CodigoUsuario`, `Nombre`, `Email`, `Perfil`, `Contrasena` (hash, solo se llena al consultar para el login), `Estado`. |
| Datos | `Conexion.cs` | `Conexion.Crear()` devuelve un `SqlConnection` con la cadena `AguasPueblo` leída de `App.config`. Es el único lugar donde se lee la cadena. |
| Datos | `DatosException.cs` | `DatosException` con la propiedad `Tipo` (enum `TipoErrorDatos`: `Duplicado`, `Conexion`, `Otro`). |
| Datos | `ManejadorErrores.cs` | `Convertir(SqlException)` a `DatosException`: errores 2627 y 2601 = Duplicado; -1, 2, 53, 4060 y 18456 = Conexion; el resto = Otro. |
| Datos | `UsuarioDatos.cs` | `ObtenerParaLogin(email)` llama a `Usuarios_ObtenerParaLogin`; devuelve `Usuario?` (null si el correo no existe). |
| Datos | `AuditoriaDatos.cs` | `Insertar(codigoUsuario, accion, modulo, codigoProyecto?)` llama a `Auditoria_Insertar`. |
| Negocio | `NegocioException.cs` | Error con mensaje listo para mostrar. `NegocioException.Desde(DatosException)` traduce el error de datos a un mensaje claro. |
| Negocio | `Sesion.cs` | Clase estática: `Sesion.UsuarioActual` (quién inició sesión), `Iniciar(usuario)`, `Cerrar()`. Los módulos la usan para la auditoría y los permisos. |
| Negocio | `AuditoriaNegocio.cs` | Registro de auditoría reutilizable (tarjeta 15): `Registrar(codigoUsuario, accion, modulo, codigoProyecto?)`. Los textos fijos están en `AuditoriaNegocio.Acciones` (hoy solo `InicioSesion` = "Inicio de sesion") y `AuditoriaNegocio.Modulos` (hoy solo `Acceso` = "Acceso"). Cada módulo nuevo agrega ahí sus textos y nadie los escribe a mano. |
| Negocio | `UsuarioNegocio.cs` | `IniciarSesion(email, contrasena)`: ver el flujo más abajo. |
| WPF | `App.xaml` | `StartupUri="frmLogin.xaml"`: la aplicación arranca en el login. |
| WPF | `frmLogin.xaml` y `.xaml.cs` | Pantalla de inicio de sesión. Controles: `lblTitulo`, `lblSubtitulo`, `lblEmail`, `txtEmail`, `lblContrasena`, `pwdContrasena`, `lblMensaje` (muestra los errores), `btnIniciarSesion` (es el botón predeterminado, responde a Enter), dentro de `pnlPrincipal`. |
| WPF | `MainWindow.xaml` y `.xaml.cs` | **Provisional.** Se abre tras un login correcto y solo muestra el nombre y el perfil en el título. La tarjeta 6 la convierte en el formulario principal con menú por rol (por estándar debería llamarse `frmPrincipal`). |
| WPF | `App.config` | Cadena de conexión real de cada computadora. **Está en `.gitignore`, no se sube.** |
| WPF | `App.config.example` | Plantilla que sí se sube, con `TU_SERVIDOR`. Cada integrante la copia como `App.config` y pone su servidor. |

Paquetes NuGet: `AguasPueblo.Datos` usa `Microsoft.Data.SqlClient` y `System.Configuration.ConfigurationManager`; `AguasPueblo.Negocio` usa `BCrypt.Net-Next`. Al compilar salen 4 advertencias amarillas `NU1902` y `NU1903` sobre `System.Security.Cryptography.Pkcs` 9.0.18 (dependencia interna de SqlClient). No impiden nada; se arreglan más adelante actualizando los paquetes.

Cadena de conexión (en `App.config`, nombre `AguasPueblo`):

```
Server=TU_SERVIDOR;Database=Aguas_para_el_Pueblo2;Trusted_Connection=True;TrustServerCertificate=True;
```

#### Cómo funciona `UsuarioNegocio.IniciarSesion` (en este orden)

1. Si el correo o la contraseña vienen vacíos: error "Ingrese su correo y su contraseña."
2. Llama a `UsuarioDatos.ObtenerParaLogin`. Si hay error de datos, lo traduce con `NegocioException.Desde`.
3. Si el correo no existe **o** la contraseña no coincide con el hash (`BCrypt.Net.BCrypt.Verify`): el mismo mensaje en ambos casos, "Correo o contraseña incorrectos.", para no revelar qué correos están registrados. Un hash con formato inválido cuenta como contraseña incorrecta.
4. Solo después de comprobar la contraseña, si el `Estado` no es `Activo`: "Su usuario está inactivo. Comuníquese con el administrador."
5. Borra el hash del objeto `Usuario` (no se queda en memoria).
6. Registra la auditoría (`AuditoriaNegocio.Registrar` con `InicioSesion` y `Acceso`). Si la auditoría falla, el login falla con el mensaje correspondiente y no se abre sesión.
7. `Sesion.Iniciar(usuario)` y devuelve el usuario. `frmLogin` abre `MainWindow` y se cierra.

Mensajes que ve el usuario según el error de datos (`NegocioException.Desde`): Conexion = "No se pudo conectar con la base de datos. Revise la configuración e intente de nuevo."; Duplicado = "Ya existe un registro con esos datos."; Otro = "Ocurrió un error inesperado. Intente de nuevo."

#### Patrón para programar cualquier módulo nuevo

1. **Entidades**: la clase con las mismas propiedades que las columnas de la tabla (nombres iguales). Los estados y perfiles se toman de `Estados` y `Perfiles`.
2. **Datos**: `<Entidad>Datos`, un método por procedimiento almacenado. Se usa `SqlCommand` con `CommandType.StoredProcedure`, parámetros tipados (`comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = ...`, con `DBNull.Value` para los opcionales), `using` en conexión, comando y lector, y `catch (SqlException ex) { throw ManejadorErrores.Convertir(ex); }`. Los INSERT usan `ExecuteScalar` (devuelven el código nuevo); los UPDATE usan `ExecuteNonQuery` (devuelve filas cambiadas, 0 = el código no existe).
3. **Negocio**: `<Entidad>Negocio`. Valida reglas y permisos por perfil (`Sesion.UsuarioActual.Perfil`), llama a Datos, captura `DatosException` y lanza `NegocioException.Desde(ex)`. Registra la auditoría con `AuditoriaNegocio.Registrar`, agregando antes sus textos a `Acciones` y `Modulos`. La contraseña se convierte en hash aquí.
4. **WPF**: `frm<Nombre>`, controles con los prefijos de la tabla de arriba. Solo llama a clases de Negocio y muestra `ex.Message` de `NegocioException` (en `lblMensaje` o un cuadro de mensaje). Nunca referencia `Datos` ni escribe SQL.

## 4. Base de datos

Script vigente: `BaseDeDatos/Aguas_para_el_Pueblo_v3.sql` (13 tablas). Reemplaza a la v2.

**Nombre de la base de datos: `Aguas_para_el_Pueblo2`.** Es el nombre oficial y todo el equipo debe usar exactamente ese: el script de creación, los archivos de procedimientos (`USE Aguas_para_el_Pueblo2;`) y la cadena de conexión de la capa de datos. El nombre del archivo del script (`..._v3.sql`) no es el de la base de datos.

Reglas de diseño:

- Llave primaria de cada tabla: `Codigo<Tabla>` (por ejemplo `CodigoProyecto`). Las llaves foráneas llevan el mismo nombre que la llave a la que apuntan. Los códigos los genera el sistema (autoincrementales); el usuario nunca los escribe. Excepción: `Configuracion`, cuya llave es `NombreCompania`.
- Todos los campos de estado se llaman `Estado`.
- No se guardan datos calculables ni repetidos. Los cálculos se hacen en C# (capa de negocio).
- Auditoría siempre pertenece a un usuario existente.
- Contraseñas: se guarda un **hash BCrypt** en `Usuarios.Contrasena` (VARCHAR 255). El hash se genera en la capa de negocio y nunca se guarda la contraseña en texto plano.
- Inicios de sesión: no hay tabla propia. Cada inicio de sesión exitoso se registra en `Auditoria` con Accion = "Inicio de sesion" y Modulo = "Acceso" (así, sin tilde, es el texto exacto que guarda el código).
- Auditoría: todo módulo que registra, modifica o desactiva información (ingresos, egresos, proyectos, usuarios, inicio de sesión, etc.) guarda una fila en `Auditoria` de forma automática, llamando al registro de auditoría reutilizable (tarjeta 15). Los textos de Accion y Modulo son predeterminados y están definidos en ese registro; ningún módulo los escribe a mano. La pantalla de Configuración no se audita (solo se actualiza). El Gerente y el Administrador consultan la auditoría; el Contador no (permiso de la tarjeta 22).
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
3. Si coincide, entra al sistema y se inserta una fila en `Auditoria`: el `CodigoUsuario` de quien entró, Accion "Inicio de sesion", Modulo "Acceso", `CodigoProyecto` vacío. La fecha y hora las pone la base de datos sola.
4. Ese historial se consulta después en la pantalla de auditoría (CU-29).

El primer usuario Administrador no viene en el script porque su contraseña debe guardarse con hash. Se crea desde C#. Mientras tanto, para desarrollar, cada integrante inserta en su base local un usuario de prueba (ver sección 8).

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

## 5. Perfiles de usuario y permisos

Gerente, Contador, Administrador. Los permisos se controlan en la capa de negocio (tarjeta 22): cada método de `Negocio` revisa `Sesion.UsuarioActual.Perfil` contra esta tabla antes de actuar. La tabla sale de los casos de uso del proyecto (columna Actor).

| CU | Caso de uso | Gerente | Contador | Administrador |
|---|---|---|---|---|
| CU-01 | Autenticar usuario / Iniciar sesión | Sí | Sí | Sí |
| CU-02 | Crear usuario | Sí | - | - |
| CU-03 | Modificar usuario | Sí | - | - |
| CU-04 | Desactivar usuario | Sí | - | - |
| CU-05 | Consultar usuarios | Sí | Sí | Sí |
| CU-06 | Registrar ingreso | Sí | Sí | - |
| CU-07 | Modificar ingreso | Sí | Sí | - |
| CU-08 | Consultar historial de ingresos | Sí | Sí | - |
| CU-09 | Eliminar ingreso | Sí | Sí | - |
| CU-10 | Registrar egreso | Sí | Sí | - |
| CU-11 | Modificar egreso | Sí | Sí | - |
| CU-12 | Consultar egresos | Sí | Sí | - |
| CU-13 | Eliminar egreso | Sí | Sí | - |
| CU-14 | Gestionar proveedores | Sí | Sí | - |
| CU-15 | Gestionar categorías | Sí | Sí | - |
| CU-16 | Crear proyecto / Dar de alta frente de trabajo | Sí | Sí | - |
| CU-17 | Modificar proyecto | Sí | Sí | - |
| CU-18 | Agregar subproyecto | Sí | Sí | - |
| CU-19 | Modificar subproyecto | Sí | Sí | - |
| CU-20 | Consultar subproyectos | Sí | Sí | - |
| CU-21 | Eliminar subproyecto | Sí | Sí | - |
| CU-22 | Consultar proyecto / Obtener por ID | Sí | Sí | - |
| CU-23 | Eliminar proyecto | Sí | - | - |
| CU-24 | Asignar / Formular presupuesto | Sí | Sí | - |
| CU-25 | Monitorear presupuesto (Verificar alertas) | Sí | Sí | - |
| CU-26 | Generar reporte financiero | Sí | Sí | - |
| CU-27 | Visualizar reportes (Solo lectura) | Sí | Sí | Sí |
| CU-28 | Consultar historial de reportes | Sí | Sí | Sí |
| CU-29 | Consultar auditoría | Sí | - | Sí |

Resumen por perfil:

- **Gerente:** puede realizar los 29 casos de uso. Es el único que crea, modifica y desactiva usuarios (CU-02 a CU-04) y el único que elimina proyectos (CU-23). Gestiona ingresos, egresos, proveedores, categorías, proyectos, subproyectos, presupuesto y reportes.
- **Contador:** trabaja la parte financiera: ingresos, egresos, proveedores, categorías, proyectos y subproyectos, presupuesto, monitoreo de presupuesto y generación de reportes. No gestiona usuarios, no elimina proyectos ni consulta la auditoría (CU-29).
- **Administrador:** perfil de consulta. Puede iniciar sesión (CU-01), consultar usuarios (CU-05), visualizar reportes en solo lectura (CU-27), consultar el historial de reportes (CU-28) y consultar la auditoría (CU-29). No registra ni modifica ingresos, egresos, proyectos ni presupuesto, y no gestiona usuarios.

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

## 7. Forma de trabajo con Git

- `main` solo contiene código revisado y funcionando. Nadie sube directo a `main`.
- Una rama por tarjeta: `CU-05-login`, `CU-14-proveedores`, etc.
- Al terminar se abre un Pull Request y Gustavo (QA) lo revisa antes de unirlo.
- La cadena de conexión real no se sube. Se sube un archivo de ejemplo (`App.config.example`) y el real queda en `.gitignore`.
- El script SQL vive en `BaseDeDatos/`. Cualquier cambio a la base de datos se hace en una versión nueva del script y se avisa al equipo.
- Los procedimientos almacenados van en archivos aparte del script de la base de datos, también en `BaseDeDatos/` (por ejemplo `Procedimientos_Semana1.sql`). Cada procedimiento se escribe con `CREATE OR ALTER PROCEDURE`, así el archivo se puede volver a ejecutar sin borrar nada.

Repositorio: https://github.com/GAMO7071/Aguas_Para_el_Pueblo (privado). Carpeta local sugerida: `C:\Proyectos\Aguas_Para_el_Pueblo`. Contenido de la raíz: `AguasPueblo.slnx`, las 4 carpetas de proyectos, `BaseDeDatos/`, `CONTEXTO.md`, `README.md`, `.gitignore`.

Cómo se trabaja cada tarjeta (probado con el login, rama `CU-01-login`):

1. En Visual Studio: cambiar a `main` y hacer **Pull** (flecha hacia abajo) para tener lo último.
2. Crear la rama: `Git > Nueva rama`, con el nombre de la tarjeta, basada en `main` (por ejemplo `CU-14-categorias`). Crear una rama no cambia archivos; los cambios aparecen después, en la ventana *Cambios de Git*.
3. Programar. Hacer commits pequeños y seguidos, con mensaje en español en imperativo ("Agregar capa de datos del login"). Un commit por capa funciona bien.
4. **Push** (flecha hacia arriba; la primera vez en esa rama pide publicarla).
5. En GitHub aparece el botón verde **Compare & pull request**. Título con el código de la tarjeta (por ejemplo "CU-01 Inicio de sesión") y una descripción corta. Se abre **un Pull Request por tarjeta, cuando ya está terminada y probada**, no antes.
6. Gustavo revisa en **Files changed** (rojo con `-` = líneas quitadas, verde con `+` = líneas nuevas) y, si está bien, presiona **Merge pull request**. Si hay que corregir algo, se corrige en la misma rama, se hace push y el Pull Request se actualiza solo.
7. Todos cambian a `main` y hacen Pull antes de crear su siguiente rama.

Antes de cada commit, revisar *Cambios de Git*: no debe aparecer `App.config`, ni carpetas `bin` u `obj`, ni scripts con datos de prueba. Push es subir, Pull es traer, Pull Request es pedir que la rama se una a `main`; son cosas distintas.

Los colaboradores se invitan en GitHub: repositorio > Settings > Collaborators > Add people (con su usuario o correo de GitHub). Cada uno debe aceptar la invitación que le llega al correo. Con permiso de escritura, GitHub **no impide** subir directo a `main`; la regla de pasar por Pull Request es un acuerdo del equipo. La protección de rama (Settings > Branches) puede no estar disponible en repositorios privados según el plan de GitHub.

## 8. Preparar la computadora de cada integrante

1. Tener cuenta de GitHub y aceptar la invitación al repositorio.
2. Instalar **Visual Studio 2026** (el morado, no VS Code) con la carga de trabajo ".NET desktop development".
3. Clonar el repositorio (Visual Studio > Clonar un repositorio) en `C:\Proyectos\Aguas_Para_el_Pueblo`. El campo de ruta debe incluir el nombre del repositorio al final. Configurar el nombre y el correo de Git (Git > Configuración).
4. Abrir `AguasPueblo.slnx`. Visual Studio restaura los paquetes NuGet solo.
5. Crear el `App.config`: en el Explorador de archivos, entrar a `AguasPueblo.WPF`, copiar `App.config.example` y renombrar la copia a `App.config` (activar *Ver > Mostrar > Extensiones de nombre de archivo* para no terminar con `.txt`). Abrirla y cambiar `TU_SERVIDOR` por el servidor propio, el mismo que se escribe en SQL Server Management Studio (por ejemplo `DESKTOP-XXXX\SQLEXPRESS`). Al ser un archivo ignorado por Git, no aparece en *Cambios de Git*; eso es lo correcto.
6. En SQL Server Management Studio ejecutar, en este orden: `BaseDeDatos/Aguas_para_el_Pueblo_v3.sql` y `BaseDeDatos/Procedimientos_Semana1.sql` (ambos con la base `Aguas_para_el_Pueblo2`). Más adelante se ejecutan los archivos de procedimientos de las semanas siguientes. Jari es quien confirma que los scripts corren sin errores.
7. Insertar el usuario de prueba (abajo), compilar con Ctrl+Mayús+B y ejecutar con F5.

**Usuario de prueba (solo desarrollo, base local).** Correo `admin@prueba.com`, perfil Administrador, contraseña `Admin2026*`. En la base no se guarda la contraseña sino su hash BCrypt:

```sql
USE Aguas_para_el_Pueblo2;
GO

INSERT INTO Usuarios (Nombre, Email, Perfil, Contrasena)
VALUES ('Administrador de Prueba', 'admin@prueba.com', 'Administrador',
        '$2a$11$MFJLo491KC895vpuuHqpR.INQordMYRmLeYmfrOeukbtva9eFfeae');
```

Si se guarda `Admin2026*` en texto normal, el login siempre dirá "Correo o contraseña incorrectos". Este usuario es solo para probar en cada computadora; no va dentro de los scripts oficiales. Antes de la entrega final se elimina y el primer Administrador real se crea desde C# con contraseña propia.

Pruebas del login (casos de QA): campos vacíos, contraseña incorrecta, correo inexistente, usuario inactivo (`EXEC Usuarios_CambiarEstado 1, 'Inactivo'` y luego volver a `'Activo'`), inicio correcto (debe abrir la ventana principal con el nombre en el título y dejar una fila con "Inicio de sesion" y "Acceso" en `SELECT * FROM Auditoria;`) y servidor mal escrito en `App.config` (mensaje de que no se pudo conectar).

## 9. Estado del avance y pendientes (al 18 oct 2026)

Estado de las tarjetas de la semana 1 en Trello:

| Tarjeta | Estado |
|---|---|
| 3 Estructura de la solución y estándares | Hecha por Gustavo. En En revisión (QA). |
| 4 Capa de datos: conexión | Hecha por Gustavo (estaba asignada a Daniel). En main. En En revisión (QA). |
| 5 CU-01 Iniciar sesión | Hecha por Gustavo (estaba asignada a Daniel). En main. En En revisión (QA). |
| 15 Registro de auditoría reutilizable | En progreso. Existe la primera versión (`AuditoriaNegocio`, solo con inicio de sesión). Falta agregar los textos de los demás módulos y probarla. |
| 1, 2, 9 (Jari) | Scripts entregados (`Aguas_para_el_Pueblo_v3.sql`, `Procedimientos_Semana1.sql`). Falta que Jari los ejecute en SQL Server y confirme que no hay errores. |
| 6, 7, 11, 12, 13, 14 | Sin avance reportado todavía. |

Pendientes:

- Subir este `CONTEXTO.md` al repositorio y avisar al grupo que hagan Pull de `main`.
- Daniel ya no necesita programar las tarjetas 4 y 5: pasa a la 14 (categorías) y siguientes, usando el patrón de la sección 3. Avisarle.
- Tarjeta 15: ampliar `AuditoriaNegocio.Acciones` y `Modulos` con los textos de usuarios, proveedores, categorías, proyectos, ingresos, egresos, etc.
- Tarjeta 6: convertir `MainWindow` en el formulario principal con menú por rol, con opción de cerrar sesión (`Sesion.Cerrar()` ya existe pero no hay botón).
- Procedimientos que faltan: `Detalle_Proyecto` (agregar un usuario a un proyecto y listar los usuarios de un proyecto, tarjeta 17), `Configuracion` (leer y actualizar la fila única; pantalla sin responsable asignado) y los de las tarjetas 17, 18 y 24 de la semana 2.
- Datos de prueba: un script con varios usuarios (uno por perfil) y hashes BCrypt reales, cuando exista la pantalla de crear usuarios (CU-02). El primer Administrador real se crea desde C#.
- La tarjeta 1 de Trello todavía dice `Aguas_para_el_Pueblo`; el nombre oficial es `Aguas_para_el_Pueblo2`.
- Actualizar los paquetes NuGet para quitar las advertencias `NU1902` y `NU1903`.
- Opcional: activar la protección de la rama `main` si el plan de GitHub lo permite.

## 10. Cómo arrancar un chat nuevo con Claude

Adjuntar o pegar este `CONTEXTO.md` y decir, por ejemplo: "Lee `CONTEXTO.md`. Hoy toca la tarjeta 14 (CU-15 Gestionar categorías)". Claude debe seguir las reglas de las secciones 3, 4 y 7, y programar con el patrón de la sección 3. Si el trabajo toca la base de datos, adjuntar también los scripts de `BaseDeDatos/` (Claude no ve el repositorio por sí solo).

## 11. Notas para Claude sobre cómo trabajar con Gustavo

- Responder en español, paso a paso y explicando para qué sirve cada cosa. Gustavo es principiante en Git y Visual Studio; no dar por sabidos los menús ni los nombres de las ventanas. Usa Visual Studio 2026 en español y suele mandar capturas de pantalla.
- Cuando se pida código, dar el nombre exacto del archivo y en qué proyecto va. Para archivos XAML y de configuración, dar el **archivo completo** y no fragmentos. Un fragmento de `App.xaml` sin el `>` final rompió la compilación una vez.
- Claude no puede compilar C# en su entorno. El código se comprueba al compilar en Visual Studio (Ctrl+Mayús+B); si falla, Gustavo pega el error y se corrige.
- Respetar los estándares de la sección 3 (nombres en español sin tildes ni ñ, prefijos de controles, estados en `Estados`, textos de auditoría en un solo lugar). En los textos que ve el usuario sí van tildes y eñes.
- Gustavo es QA: al terminar un módulo conviene darle una tabla de casos de prueba con el resultado esperado.
- Para cualquier dato de la base, usar solo procedimientos almacenados; si falta uno, proponerlo como procedimiento nuevo en el archivo de la semana que corresponda.
- No subir al repositorio contraseñas ni cadenas de conexión reales. Los hashes y usuarios de prueba son solo para uso local.
- Decisiones ya tomadas que no hay que volver a discutir: base `Aguas_para_el_Pueblo2`; .NET 10 con Visual Studio 2026; contraseñas con BCrypt generadas en Negocio; estados como texto con `CHECK` y radio buttons; sin consultas SQL en el código; sin tabla de inicios de sesión (se usa `Auditoria`); `Configuracion` con una sola fila y solo `UPDATE`.
