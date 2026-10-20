# CONTEXTO DEL PROYECTO

Archivo para que cualquier persona (o cualquier chat con Claude) entienda el proyecto sin tener que volver a explicarlo. Mantenerlo actualizado cuando cambie una decisión.

**Última actualización: 20 de octubre de 2026.** **La semana 1 está completa y cerrada.** Hay en `main`: base de datos y procedimientos, inicio de sesión (CU-01), auditoría reutilizable, proveedores (CU-14), categorías (CU-15), formulario principal con menú por perfil, gestión de usuarios (CU-02 a CU-05), la clase `Validador`, el mensaje común de pantallas (`Estilos.cs`) y el **diseño visual completo** (paleta azul agua y logo). Todo el código de `main` está en el **estilo simple** (un solo estilo). La QA de la semana 1 la hizo Gustavo y todas las tarjetas, incluidas la 7 y la 8, están en Hecho en Trello. **La semana 2 (proyectos, presupuesto, ingresos y egresos) todavía no empieza.** Para saber qué falta, ver la sección 9. **Si eres Claude, lee las secciones 11 y 12 antes de escribir código**: ahí está cómo trabaja Gustavo y qué ha ayudado (o faltado) en este proyecto.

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
| Pantallas (`WPF`) | `frm<Nombre>` (tanto ventanas como controles de usuario) | `frmLogin`, `frmUsuarios` |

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
| Panel / Grid / StackPanel / ContentControl | `pnl` | `pnlFiltros` |
| Menu / MenuItem | `mnu` / `mni` | `mniUsuarios` |

Reglas generales:

- Los estados (`Activo`, `Inactivo`, `Finalizado`) se definen una sola vez en `Entidades` (un `enum` o constantes) y las pantallas los muestran con radio buttons; nadie los escribe a mano. Lo mismo con los perfiles (`Perfiles`).
- Los textos de Accion y Modulo de la auditoría también se definen en un solo lugar (`AuditoriaNegocio.Acciones` y `AuditoriaNegocio.Modulos`) y los demás módulos los usan.
- La contraseña se convierte en hash BCrypt en `Negocio`, nunca en la pantalla ni en la base de datos.
- La capa de datos atrapa los errores de la base (por ejemplo, datos repetidos) y la de negocio los convierte en mensajes claros. La pantalla nunca muestra errores técnicos al usuario.
- No se escribe SQL en el código: solo se llaman procedimientos almacenados.
- **Pantallas: solo `frmLogin` y `frmPrincipal` son ventanas (`Window`). Todos los módulos (proveedores, categorías, usuarios, proyectos, etc.) son `UserControl` que se muestran dentro de `frmPrincipal`, a la derecha del menú lateral.** En Visual Studio se crean con *clic derecho en `AguasPueblo.WPF` > Agregar > Control de usuario (WPF)*, no con "Ventana". El XAML empieza con `<UserControl ...>` (sin `Title`, `Width`, `Height` ni `WindowStartupLocation`) y la clase hereda de `UserControl`. Si el XAML y el `.cs` no coinciden, sale el error CS0263.
- Cada módulo se "enciende" agregando un solo `case` en el método `AbrirModulo` de `frmPrincipal.xaml.cs`. No se toca nada más de `frmPrincipal`.
- **Diseño visual: nadie escribe colores ni tamaños sueltos.** Los colores viven solo en `Colores.xaml` y los estilos en `Estilos.xaml` (ver "Diseño visual" más abajo). Toda pantalla nueva se arma copiando `frmProveedores.xaml` como base.
- **Validaciones repetidas van en `Validador`** (texto obligatorio, largo máximo, correo, y más adelante monto). Ningún `...Negocio` vuelve a escribir su propio `Vacio()` ni su propia revisión de correo.
- El mensaje de error o éxito de una pantalla se muestra con `Estilos.MostrarMensaje(lblMensaje, mensaje, esError)`; la pantalla no pinta colores por su cuenta.

### Estilo de código: simple, como se vio en clase (decisión del 19 oct 2026)

Todo el código nuevo se escribe con las construcciones básicas que vieron en la materia, aunque salga más largo. Es una regla del proyecto, no una preferencia del momento. Para Claude y para todo el equipo:

| Usar | Evitar | Cómo se escribe en su lugar |
|---|---|---|
| Una variable por cada paso (`string nombre = txtNombre.Text;`) | Meter varios pasos en una sola línea (`Convert.ToInt32(comando.ExecuteScalar())`) | Guardar cada resultado en su variable y usarla en la línea siguiente |
| `if / else` y `switch` | Operador `? :` (ternario) y `??` | `if (x == null) { ... } else { ... }` |
| `new Clase()` y asignar las propiedades una por una (`categoria.Nombre = nombre;`) | Inicializadores de objeto `new Clase { ... }` | Línea por línea |
| `for`, `foreach`, `while` | LINQ (`.Select`, `.Where`, `.ToList()`) | Un ciclo con una lista (`List<T>`) |
| Un método con nombre para cada evento (`Loaded += CargarPantalla;`) | Funciones lambda (`(s, e) => ...`) | Método aparte |
| Comparar con `==` o `!=` y revisar `null` con `if` | `as`, `is not`, `?.` | `if (control.SelectedItem != null) { ... }` |
| `using (SqlConnection conexion = Conexion.Crear()) { ... }` con llaves | `using` sin llaves (`using SqlConnection x = ...;`) | Bloque `using` con llaves |
| Constructores simples, sin clases hijas ni herencia innecesaria | Interfaces, genéricos propios, patrones avanzados | Clases directas |
| Comentarios cortos que digan para qué sirve cada método | Comentarios largos o decorados en cada línea | Una o dos líneas por método |

Se **mantienen** (son parte de la arquitectura y no se simplifican): `try / catch / throw` (la capa de datos atrapa el error de SQL y la de negocio lo convierte en mensaje; se explicó a Gustavo y lo aceptó), las constantes `const` y las clases `static` de `Estados`, `Perfiles`, `TiposCategoria` y `AuditoriaNegocio.Acciones` (así los textos se escriben una sola vez), `private readonly` en los campos de las clases, los tipos que aceptan nulo (`string?`, `int?`) y `namespace AguasPueblo.Capa;` de ámbito de archivo.

**Estado (20 oct 2026): la reescritura de `main` a este estilo ya se hizo.** Se reescribieron las capas Datos y Negocio y las cinco pantallas, sin cambiar el comportamiento (mismos mensajes, permisos y validaciones). Ya no hay "dos estilos": los archivos de `main` son el modelo a copiar. Detalles que quedaron como norma:

- En Datos, cada bloque es `using (SqlConnection conexion = Conexion.Crear()) { ... }` con llaves, y los parámetros opcionales usan el ayudante privado `ValorONulo(string?)`, que devuelve `DBNull.Value` si el texto viene vacío.
- `Conexion.Crear()` revisa con `if` que exista la cadena `AguasPueblo` en `App.config` (no usa `?.`).
- Las pantallas usan métodos con nombre (`CargarPantalla`) en lugar de lambdas, y los filtros se arman con `if/else`.
- Se aceptan `is Button` con conversión (cast) y `Enum.TryParse(..., out valor)` porque son construcciones básicas; lo que se evita es `is not`, `as`, `?.`, `?:` y `??`.

No se cambia código que ya funciona si Gustavo no lo pide.

### Validaciones comunes: clase `Validador` (Negocio)

Clase estática que concentra las revisiones que antes se repetían en cada `...Negocio`. Cada método devuelve el valor ya limpio (sin espacios sobrantes) o lanza `NegocioException` con el mensaje que ve el usuario. Los mensajes los pasa quien llama, así cada módulo conserva su texto ("El nombre del proveedor es obligatorio.", etc.).

| Método | Qué hace |
|---|---|
| `Vacio(texto)` | Texto vacío o solo espacios = `null`; si trae texto, lo devuelve con `Trim()`. |
| `TextoObligatorio(valor, mensajeVacio, maximo, mensajeLargo)` | No puede quedar vacío ni pasar del largo máximo. Devuelve el texto limpio. |
| `TextoOpcional(valor, maximo, mensajeLargo)` | Puede quedar vacío (devuelve `null`); si trae texto, no puede pasar del máximo. |
| `CorreoObligatorio(valor, mensajeVacio)` | No vacío, de hasta 100 caracteres y con formato válido. |
| `CorreoOpcional(valor)` | Puede quedar vacío; si trae texto se valida igual. |
| `ValidarFormatoCorreo` (privado) | Revisa largo (100) y formato con `MailAddress.TryCreate`. |

Usada en `ProveedorNegocio`, `CategoriaNegocio` y `UsuarioNegocio` (en `ValidarYLimpiar`). Lo que es propio de un módulo se queda en ese módulo (tipo de categoría, perfil de usuario, reglas de contraseña de 8 a 72 caracteres).

**Falta agregar `Validador.Monto(texto, permitirCero)` antes de ingresos y egresos (semana 2).** Ya está diseñado: usa `decimal.TryParse(texto, out monto)`; mensajes "Ingrese el monto.", "El monto no es un número válido.", "El monto no puede ser negativo.", "El monto debe ser mayor que 0." (si `permitirCero` es falso, para ingresos y egresos; el presupuesto sí admite 0), "El monto no puede tener más de 2 decimales." (compara `decimal.Round(monto, 2)` con el monto) y "El monto es demasiado grande." (máximo 9999999999.99m, por la columna DECIMAL(12,2)).

### Diseño visual y estilos comunes (hecho el 20 oct 2026)

Paleta tomada del logo (azul índigo) y del tema del proyecto (agua). Todo vive en dos diccionarios de recursos de `AguasPueblo.WPF`:

- **`Colores.xaml`**: solo pinceles (`SolidColorBrush`). `ColorMarino` #2A166F (índigo del logo, menú lateral), `ColorPrincipal` #00838F (botones y acentos), `ColorPrincipalOscuro` #006064, `ColorAcento` #00ACC1, `ColorAcentoClaro` #E0F7FA, `ColorSeleccion` #B2EBF2, `ColorFilaAlterna` #F1FAFB, `ColorFondo` #F4F7F9, `ColorTarjeta` #FFFFFF, `ColorBorde` #D5DEE3, `ColorTexto` #263238, `ColorTextoSuave` #607D8B, `ColorError` #C62828, `ColorExito` #2E7D32.
- **`Estilos.xaml`**: se une a `Colores.xaml` por su cuenta (`MergedDictionaries`). Estilos con nombre: `EstiloBotonPrimario`, `EstiloBotonSecundario`, `EstiloBotonMenu`, `EstiloTitulo`, `EstiloSubtitulo`, `EstiloEncabezadoTabla`, `EstiloCeldaTabla`, `EstiloFilaTabla`. Estilos implícitos (se aplican solos a todos los controles de ese tipo): `TextBox`, `PasswordBox`, `ComboBox`, `GroupBox` (tarjeta con borde redondeado) y `DataGrid` (filas alternadas, encabezado oscuro, selección aqua).
- **`App.xaml`** une solo `Estilos.xaml` en `Application.Resources`. Si se agrega otro diccionario, se une dentro de `Estilos.xaml` o en `App.xaml`, siempre **antes** de usarlo (con `StaticResource` el recurso debe estar definido antes).
- **`Estilos.cs`** (clase estática): `Estilos.MostrarMensaje(TextBlock etiqueta, string mensaje, bool esError)` pone el texto en `lblMensaje` y su color con `SetResourceReference` (rojo `ColorError` o verde `ColorExito`). Los tres `.xaml.cs` de módulos lo usan desde su método `MostrarMensaje`.
- **Logo:** `Imagenes/logo.png` (color) y `Imagenes/logo_blanco.png` (para fondo oscuro) dentro de `AguasPueblo.WPF`. **Acción de compilación = Recurso** (si queda en "Contenido" o "Ninguna" la imagen no aparece). Se referencian con `Source="/Imagenes/logo.png"`.
- **Pantallas ya con el diseño:** `frmLogin` (fondo degradado índigo a aqua, tarjeta blanca con sombra y logo), `frmPrincipal` (menú lateral índigo de 230 px con logo blanco, barra superior blanca, el logo y "Bienvenido" se ocultan al abrir un módulo), `frmProveedores`, `frmCategorias` y `frmUsuarios`.

Medidas que se usan en los módulos (para que todas se vean iguales): margen exterior `24,20`; filtros en un `StackPanel` sin tarjeta, controles de alto 34; `DataGrid` con `MinHeight` 180; formulario dentro de un `GroupBox` (tarjeta) con campos de alto 34 y botones de alto 34 con `Padding` 20,0; `lblMensaje` con `MinHeight` 24 y `FontWeight` SemiBold. **Receta para una pantalla nueva:** copiar `frmProveedores.xaml` y `.xaml.cs`, renombrar la clase y los controles, cambiar columnas del `DataGrid` y campos del formulario, y agregar el `case` en `AbrirModulo`.

### Código existente en `main` (al 20 oct 2026)

Ya está programado el inicio de sesión, la auditoría reutilizable, proveedores, categorías, el formulario principal, los usuarios, el `Validador` y el diseño visual. `frmProveedores`, `frmCategorias` y `frmUsuarios` sirven de modelo de estructura para todos los módulos (el estilo de escritura es el de la sección "Estilo de código"). Namespaces: `AguasPueblo.Entidades`, `AguasPueblo.Datos`, `AguasPueblo.Negocio`, `AguasPueblo.WPF`. Se usan namespaces de ámbito de archivo (`namespace AguasPueblo.Datos;`), una clase por archivo y solo los `using` necesarios.

| Proyecto | Archivo | Qué hace |
|---|---|---|
| Entidades | `Estados.cs` | Constantes `Activo`, `Inactivo`, `Finalizado`. Único lugar donde se escriben. |
| Entidades | `Perfiles.cs` | Constantes `Gerente`, `Contador`, `Administrador`. |
| Entidades | `Usuario.cs` | `CodigoUsuario`, `Nombre`, `Email`, `Perfil`, `Contrasena` (hash, solo se llena al consultar para el login), `Estado`. |
| Entidades | `Proveedor.cs` | `CodigoProveedor`, `Nombre`, `RTN`, `Telefono?`, `Email?`, `Estado`. |
| Entidades | `Categoria.cs` | `CodigoCategoria`, `Nombre`, `Tipo`, `Descripcion?`, `Estado`. |
| Entidades | `TiposCategoria.cs` | Constantes `Ingreso`, `Egreso`, `Proyecto`: los únicos valores que acepta la base en `Categoria.Tipo`. |
| Datos | `Conexion.cs` | `Conexion.Crear()` devuelve un `SqlConnection` con la cadena `AguasPueblo` leída de `App.config`. Es el único lugar donde se lee la cadena. |
| Datos | `DatosException.cs` | `DatosException` con la propiedad `Tipo` (enum `TipoErrorDatos`: `Duplicado`, `Conexion`, `Otro`). |
| Datos | `ManejadorErrores.cs` | `Convertir(SqlException)` a `DatosException`: errores 2627 y 2601 = Duplicado; -1, 2, 53, 4060 y 18456 = Conexion; el resto = Otro. |
| Datos | `UsuarioDatos.cs` | `ObtenerParaLogin(email)`, `Insertar(usuario, hash)`, `Modificar(usuario, hash?)`, `CambiarEstado`, `Listar(texto, perfil, estado)` y `ObtenerPorCodigo`. Los listados nunca traen la contraseña. |
| Datos | `ProveedorDatos.cs` | `Insertar`, `Modificar`, `CambiarEstado`, `Listar(texto, estado)` y `ObtenerPorCodigo`. |
| Datos | `CategoriaDatos.cs` | `Insertar(categoria)`, `Modificar(categoria)`, `CambiarEstado(codigo, estado)`, `Listar(texto, tipo, estado)` y `ObtenerPorCodigo`. `Listar(null, TiposCategoria.Egreso, Estados.Activo)` sirve para llenar los combos de ingresos, egresos y proyectos. |
| Datos | `AuditoriaDatos.cs` | `Insertar(codigoUsuario, accion, modulo, codigoProyecto?)` llama a `Auditoria_Insertar`. |
| Negocio | `NegocioException.cs` | Error con mensaje listo para mostrar. `NegocioException.Desde(DatosException)` traduce el error de datos a un mensaje claro. |
| Negocio | `Sesion.cs` | Clase estática: `Sesion.UsuarioActual` (quién inició sesión), `Iniciar(usuario)`, `Cerrar()`. Los módulos la usan para la auditoría y los permisos. |
| Negocio | `AuditoriaNegocio.cs` | Registro de auditoría reutilizable (tarjeta 15): `Registrar(codigoUsuario, accion, modulo, codigoProyecto?)`. Los textos fijos están en `AuditoriaNegocio.Acciones` (inicio de sesión, crear/modificar/desactivar/reactivar usuario, categoría y proveedor, crear/modificar proyecto y subproyecto, asignar presupuesto, registrar/modificar ingreso y egreso, generar reporte) y `AuditoriaNegocio.Modulos` (Acceso, Usuarios, Categorias, Proveedores, Proyectos, Subproyectos, Presupuesto, Ingresos, Egresos, Reportes). Los textos van sin tildes y con un máximo de 50 caracteres. Las acciones de "Eliminar" no existen todavía (ver sección 9). |
| Negocio | `OpcionMenu.cs` | Enum con las opciones del menú lateral: `Inicio`, `Ingresos`, `Egresos`, `Proyectos`, `Presupuestos`, `Reportes`, `Proveedores`, `Usuarios`, `Categorias`, `Auditoria`, `Configuracion`. |
| Negocio | `Permisos.cs` | `PuedeVer(perfil, opcion)` dice qué opciones del menú ve cada perfil (tabla de la sección 5) y `PuedeGestionarUsuarios(perfil)` (solo el Gerente). La tarjeta 22 seguirá agregando aquí los demás permisos. |
| Negocio | `Validador.cs` | Clase estática de validaciones repetidas (ver "Validaciones comunes" en esta sección). Falta agregarle `Monto` en la semana 2. |
| Negocio | `UsuarioNegocio.cs` | `IniciarSesion` (ver el flujo más abajo), `Insertar`, `Modificar`, `CambiarEstado`, `Listar` y `ObtenerPorCodigo`. Usa `Validador` para nombre y correo. Contraseña mínimo 8 y máximo 72 caracteres; un usuario no puede desactivarse ni cambiarse el perfil a sí mismo. |
| Negocio | `ProveedorNegocio.cs` | Validaciones de proveedores (con `Validador`) y permisos (Gerente y Contador), con auditoría. El único dato único es el RTN. |
| Negocio | `CategoriaNegocio.cs` | Validaciones de categorías (nombre obligatorio de hasta 100 caracteres y descripción de hasta 255, con `Validador`; el tipo se compara con `TiposCategoria`) y permisos (Gerente y Contador, vía `Permisos.PuedeVer(perfil, OpcionMenu.Categorias)`), con auditoría. El único dato único es el nombre. Al crear, la categoría nace `Activo`; el estado solo cambia con `CambiarEstado`. |
| WPF | `App.xaml` | `StartupUri="frmLogin.xaml"`: la aplicación arranca en el login. En `Application.Resources` une `Estilos.xaml`. |
| WPF | `Colores.xaml` | Paleta de colores (pinceles con nombre). Único lugar donde se escriben colores. |
| WPF | `Estilos.xaml` | Estilos de botones, cuadros de texto, listas desplegables, tarjetas (`GroupBox`), tablas (`DataGrid`) y títulos. Une `Colores.xaml`. |
| WPF | `Estilos.cs` | `Estilos.MostrarMensaje(etiqueta, mensaje, esError)`: pone el texto y el color (error o éxito) de `lblMensaje`. |
| WPF | `Imagenes/logo.png` y `Imagenes/logo_blanco.png` | Logos del sistema. Acción de compilación = Recurso. |
| WPF | `frmLogin.xaml` y `.xaml.cs` | Ventana (`Window`) de inicio de sesión. Controles: `lblTitulo`, `lblSubtitulo`, `lblEmail`, `txtEmail`, `lblContrasena`, `pwdContrasena`, `lblMensaje` (muestra los errores), `btnIniciarSesion` (es el botón predeterminado, responde a Enter), dentro de `pnlPrincipal`. Tras un login correcto abre `frmPrincipal` y se cierra. |
| WPF | `frmPrincipal.xaml` y `.xaml.cs` | Ventana (`Window`) principal. Menú lateral con un botón por módulo (cada uno con su `Tag` = nombre de `OpcionMenu`), barra superior con el título de la sección y el nombre y perfil del usuario, y `pnlContenido` (un `ContentControl`) donde se muestra el módulo activo. Cada perfil ve solo los botones que `Permisos.PuedeVer` le permite. `AbrirModulo` tiene un `case` por módulo ya construido (hoy: Inicio, Proveedores, Usuarios y Categorías); los demás muestran "Este módulo todavía no está disponible.". `btnCerrarSesion` llama a `Sesion.Cerrar()` y vuelve al login. Reemplazó a `MainWindow`, que ya no existe. |
| WPF | `frmProveedores.xaml` y `.xaml.cs` | `UserControl` de proveedores: lista con filtros (texto y estado), formulario con radio buttons de estado, `lblMensaje`. Modelo a copiar para los demás módulos. |
| WPF | `frmCategorias.xaml` y `.xaml.cs` | `UserControl` de categorías: lista con filtros (texto, tipo y estado), formulario (nombre, tipo, descripción) y radio buttons de estado, deshabilitados al crear una categoría nueva. |
| WPF | `frmUsuarios.xaml` y `.xaml.cs` | `UserControl` de usuarios. Solo el Gerente puede guardar; los demás perfiles ven la lista y el formulario queda bloqueado con un aviso. |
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
7. `Sesion.Iniciar(usuario)` y devuelve el usuario. `frmLogin` abre `frmPrincipal` y se cierra.

Mensajes que ve el usuario según el error de datos (`NegocioException.Desde`): Conexion = "No se pudo conectar con la base de datos. Revise la configuración e intente de nuevo."; Duplicado = "Ya existe un registro con esos datos."; Otro = "Ocurrió un error inesperado. Intente de nuevo." Cada módulo puede dar un mensaje más específico para el duplicado (por ejemplo, "Ya existe un proveedor con ese RTN.").

#### Patrón para programar cualquier módulo nuevo

1. **Entidades**: la clase con las mismas propiedades que las columnas de la tabla (nombres iguales). Los estados y perfiles se toman de `Estados` y `Perfiles`.
2. **Datos**: `<Entidad>Datos`, un método por procedimiento almacenado. Se usa `SqlCommand` con `CommandType.StoredProcedure`, parámetros tipados (`comando.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = ...`, con `DBNull.Value` para los opcionales), `using` en conexión, comando y lector, y `catch (SqlException ex) { throw ManejadorErrores.Convertir(ex); }`. Los INSERT usan `ExecuteScalar` (devuelven el código nuevo); los UPDATE usan `ExecuteNonQuery` (devuelve filas cambiadas, 0 = el código no existe).
3. **Negocio**: `<Entidad>Negocio`. Valida reglas con `Validador` (texto, correo; monto en la semana 2) y permisos por perfil (`Sesion.UsuarioActual.Perfil`, según la tabla de la sección 5), llama a Datos, captura `DatosException` y lanza `NegocioException.Desde(ex)`. Registra la auditoría con `AuditoriaNegocio.Registrar` usando los textos que ya existen en `Acciones` y `Modulos` (si falta alguno, se agrega ahí, nunca en otro lado). Consultar no se audita. La contraseña se convierte en hash aquí.
4. **WPF**: `frm<Nombre>` como **`UserControl`** (ver la regla de pantallas en la sección 3), con controles con los prefijos de la tabla. Solo llama a clases de Negocio y muestra `ex.Message` de `NegocioException` (en `lblMensaje`, con `Estilos.MostrarMensaje`). Nunca referencia `Datos` ni escribe SQL. La pantalla se copia de `frmProveedores`. Para que aparezca en el menú, se agrega un `case` en `AbrirModulo` de `frmPrincipal.xaml.cs`.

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

**El primer usuario real debe ser un Gerente**, porque solo el Gerente crea usuarios (CU-02 a CU-04). No viene en el script porque su contraseña debe guardarse con hash: se crea desde C# o con los usuarios de prueba mientras se desarrolla (ver sección 8).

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

**Cualquier cambio a un procedimiento ya entregado o a las tablas debe avisarse al equipo y a Jari, y quedar en el archivo de procedimientos de la semana correspondiente o en una versión nueva del script de la base (nunca solo en la computadora de quien lo cambió).** Los procedimientos usan `CREATE OR ALTER`, así se pueden volver a ejecutar sin borrar nada.

**`Procedimientos_Semana1.sql`** (tarjetas 2 y 9):

| Tabla | Procedimientos |
|---|---|
| Usuarios | `Usuarios_Insertar`, `Usuarios_Modificar` (contraseña opcional), `Usuarios_CambiarEstado`, `Usuarios_Listar` (filtros: texto, perfil, estado), `Usuarios_ObtenerPorCodigo`, `Usuarios_ObtenerParaLogin` (por correo; devuelve el hash y el estado, la comparación con BCrypt la hace C#) |
| Auditoria | `Auditoria_Insertar` (usuario, acción, módulo y proyecto opcional) |
| Proveedores | `Proveedores_Insertar`, `Proveedores_Modificar`, `Proveedores_CambiarEstado`, `Proveedores_Listar` (filtros: texto, estado), `Proveedores_ObtenerPorCodigo` |
| Categoria | `Categoria_Insertar`, `Categoria_Modificar`, `Categoria_CambiarEstado`, `Categoria_Listar` (filtros: texto, tipo, estado), `Categoria_ObtenerPorCodigo` |

Firmas exactas de los de `Categoria` (probadas en SQL Server Management Studio; sirven de ejemplo de cómo dejar documentado cada procedimiento):

| Procedimiento | Parámetros | Devuelve |
|---|---|---|
| `Categoria_Insertar` | `@Nombre VARCHAR(100)`, `@Tipo VARCHAR(10)`, `@Descripcion VARCHAR(255) = NULL` | `CodigoCategoria` (SELECT; leer con `ExecuteScalar`). **No recibe `@Estado`**: la fila nace `Activo` por defecto. |
| `Categoria_Modificar` | `@CodigoCategoria INT`, `@Nombre`, `@Tipo`, `@Descripcion = NULL` | Filas cambiadas. **No recibe `@Estado`.** |
| `Categoria_CambiarEstado` | `@CodigoCategoria INT`, `@Estado VARCHAR(10)` | Filas cambiadas. Es la única vía para cambiar el estado. |
| `Categoria_Listar` | `@Texto VARCHAR(100) = NULL`, `@Tipo VARCHAR(10) = NULL`, `@Estado VARCHAR(10) = NULL` | `CodigoCategoria`, `Nombre`, `Tipo`, `Descripcion`, `Estado`, ordenado por `Nombre`. |
| `Categoria_ObtenerPorCodigo` | `@CodigoCategoria INT` | Las mismas columnas. |

Valores que acepta la base (restricciones `CHECK`): `Categoria.Tipo` solo `Ingreso`, `Egreso` o `Proyecto` (`CK_Categoria_Tipo`); `Categoria.Estado` solo `Activo` o `Inactivo` (`CK_Categoria_Estado`). Con otro valor SQL Server lanza el error 547.

## 5. Perfiles de usuario y permisos

Gerente, Contador, Administrador. Los permisos se controlan en la capa de negocio (tarjeta 22): cada método de `Negocio` revisa `Sesion.UsuarioActual.Perfil` contra esta tabla antes de actuar. La tabla sale de los casos de uso del proyecto (columna Actor). Lo que ve cada perfil en el menú lateral lo decide `Permisos.PuedeVer` (en `Negocio`), no la pantalla.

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
- **Administrador:** perfil de consulta. Puede iniciar sesión (CU-01), consultar usuarios (CU-05), visualizar reportes en solo lectura (CU-27), consultar el historial de reportes (CU-28) y consultar la auditoría (CU-29). No registra ni modifica ingresos, egresos, proyectos ni presupuesto, y no gestiona usuarios. No tiene acceso a proveedores ni a categorías.

Menú lateral por perfil (`Permisos.PuedeVer`):

| Opción | Gerente | Contador | Administrador |
|---|---|---|---|
| Inicio | Sí | Sí | Sí |
| Ingresos, Egresos, Proyectos, Presupuestos, Proveedores, Categorías | Sí | Sí | No |
| Reportes y Estadísticas | Sí | Sí | Sí |
| Usuarios | Sí (gestiona) | Sí (solo consulta) | Sí (solo consulta) |
| Auditorías | Sí | No | Sí |
| Configuración | Sí | No | No |

Configuración no aparece en la tabla de casos de uso: se supuso que solo la ve el Gerente (**pendiente de confirmar**).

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

(Las tarjetas 4, 5, 6, 7, 11, 12, 13, 14 y 15 las programó Gustavo; la 14 junto con Claude, rehecha desde cero. Ver sección 9. **Al 20 oct toda la semana 1 está en Hecho en Trello, incluidas la 7 y la 8 (QA).**)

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
- Una rama por tarjeta: `CU-05-login`, `CU-14-proveedores`, etc. **La rama se crea antes de escribir código**, a partir de `main` con el Pull hecho. Si ya se escribió código estando en `main` y todavía no se hizo commit, se crea la rama con *Git > Nueva rama* y en la ventana de archivos no confirmados se elige "Traiga los cambios a ..." (nunca "Descartar cambios"). Si ya se hizo commit en `main`, avisar antes de seguir.
- Al terminar se abre un Pull Request y Gustavo (QA) lo revisa antes de unirlo.
- **Quien abre el Pull Request lo mantiene al día con `main`.** Si GitHub dice "This branch has conflicts that must be resolved", la persona que programó la rama hace Pull de `main`, cambia a su rama, combina `main` en su rama (*Git > Administrar ramas*, clic derecho sobre `main` > Combinar en la rama actual), resuelve los conflictos en Visual Studio, compila, prueba y hace Push. No se resuelven conflictos desde el botón de GitHub y no se hace merge sin compilar y probar.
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
7. Insertar los usuarios de prueba (abajo), compilar con Ctrl+Mayús+B y ejecutar con F5.

**Usuarios de prueba (solo desarrollo, base local).** Los tres comparten la contraseña `Admin2026*`. En la base no se guarda la contraseña sino su hash BCrypt:

| Perfil | Correo | Contraseña |
|---|---|---|
| Administrador | `admin@prueba.com` | `Admin2026*` |
| Gerente | `gerente@prueba.com` | `Admin2026*` |
| Contador | `contador@prueba.com` | `Admin2026*` |

```sql
USE Aguas_para_el_Pueblo2;
GO

INSERT INTO Usuarios (Nombre, Email, Perfil, Contrasena)
VALUES ('Administrador de Prueba', 'admin@prueba.com', 'Administrador',
        '$2a$11$MFJLo491KC895vpuuHqpR.INQordMYRmLeYmfrOeukbtva9eFfeae');

INSERT INTO Usuarios (Nombre, Email, Perfil, Contrasena)
VALUES ('Gerente de Prueba', 'gerente@prueba.com', 'Gerente',
        '$2a$11$MFJLo491KC895vpuuHqpR.INQordMYRmLeYmfrOeukbtva9eFfeae');

INSERT INTO Usuarios (Nombre, Email, Perfil, Contrasena)
VALUES ('Contador de Prueba', 'contador@prueba.com', 'Contador',
        '$2a$11$MFJLo491KC895vpuuHqpR.INQordMYRmLeYmfrOeukbtva9eFfeae');
GO
```

Si se guarda `Admin2026*` en texto normal, el login siempre dirá "Correo o contraseña incorrectos". Estos usuarios son solo para probar en cada computadora; no van dentro de los scripts oficiales. Para probar los permisos hay que entrar con cada perfil. Antes de la entrega final se eliminan y el primer **Gerente** real se crea con contraseña propia.

Pruebas del login (casos de QA): campos vacíos, contraseña incorrecta, correo inexistente, usuario inactivo (`EXEC Usuarios_CambiarEstado 1, 'Inactivo'` y luego volver a `'Activo'`), inicio correcto (debe abrir la ventana principal con el menú lateral y el nombre y perfil arriba a la derecha, y dejar una fila con "Inicio de sesion" y "Acceso" en `SELECT * FROM Auditoria;`) y servidor mal escrito en `App.config` (mensaje de que no se pudo conectar).

## 9. Estado del avance y pendientes (al 20 oct 2026)

### Semana 1: completa

Todas las tarjetas están en **Hecho** en Trello, con sus criterios de aceptación marcados. La QA de la semana 1 (tarjeta 8) la hizo Gustavo y la marcó como hecha.

| Tarjeta | Estado |
|---|---|
| 1, 2, 9 (Jari) | Scripts entregados (`Aguas_para_el_Pueblo_v3.sql`, `Procedimientos_Semana1.sql`). Gustavo los ejecutó en su base sin errores y también trabaja en la base de datos. |
| 3, 4, 5, 6, 11, 12, 13, 15 | Hechas por Gustavo (varias estaban asignadas a Daniel, Yohaly y Lizzy). En main. |
| 14 CU-15 Gestionar categorías | Hecha por Gustavo con Claude (estaba asignada a Daniel). La versión de Daniel **no se unió a `main`** (conflictos y cambios innecesarios a procedimientos); se rehízo con el patrón de proveedores. Daniel debe cerrar su Pull Request sin unirlo. |
| 7 Plantilla de diseño y validaciones | Hecha por Gustavo con Claude: `Validador` (subido a `main`), `Estilos.cs`, `Colores.xaml`, `Estilos.xaml`, logo y rediseño de las cinco pantallas. Rama de trabajo del diseño: `tarjeta-7-diseno`. |
| 8 QA semana 1 | Hecha por Gustavo. |

Otros trabajos hechos fuera del plan original (20 oct): reescritura de todo `main` al estilo simple; tabla de evaluación de participantes (4 criterios de 25 puntos = 100: cooperación, responsabilidad, iniciativa y participación; un Word con una fila por integrante); y la guía de código por capas para que Gustavo pueda explicar cada archivo (`Guia_de_codigo.docx`).

### Semana 2 (19 - 25 oct): todavía no empieza

Tarjetas en la sección 6. Orden recomendado: (1) resolver las decisiones de "eliminar" con Jari; (2) agregar `Validador.Monto`; (3) proyectos y subproyectos (17, 19, 20), presupuesto (18, 21), ingresos y egresos (24, 25, 26); (4) tarjeta 22 (permisos). Cada módulo sigue el patrón de la sección 3 y se copia de `frmProveedores`.

Decisiones que bloquean a Jari (necesita respuesta antes de las tarjetas 17 y 24):

- **"Eliminar" (CU-09, CU-13, CU-21, CU-23):** para **ingresos y egresos** Gustavo aceptó **anular (cambiar el estado), no borrar de verdad**, para no perder el rastro contable. Consecuencia: `Ingresos` y `Egresos` **no tienen columna `Estado`** hoy; hay que agregarla en una versión nueva del script de la base (v4) avisando a Jari, y los listados y cálculos deben excluir lo anulado. Falta decidir lo mismo para subproyectos (CU-21) y proyectos (CU-23). También faltan las acciones de auditoría de eliminar/anular en `AuditoriaNegocio.Acciones`.
- **Administrador en ingresos y egresos:** confirmar que no los consulta (CU-08 y CU-12 son "-" en la tabla de la sección 5).
- **Pantalla de Configuración:** sin responsable ni procedimientos (`Configuracion_Obtener` y `Configuracion_Actualizar`). Ya aparece en el menú (solo el Gerente; pendiente de confirmar).

### Pendientes que siguen vigentes

- Subir este `CONTEXTO.md` al repositorio y avisar al grupo que hagan Pull de `main`. Avisar a Daniel, Yohaly y Lizzy que `main` ya tiene el diseño nuevo y que para cada pantalla nueva se copia `frmProveedores`.
- Avisar a Daniel que su Pull Request de categorías se cierra sin unir. Avisar a Yohaly y a Lizzy que sus tarjetas de la semana 1 ya las hizo Gustavo; quedan con carga libre para la semana 2.
- Corregir en Trello las descripciones de las tarjetas 4, 5, 14 y 15 (responsable y textos viejos) y el nombre de la tarjeta 1 (el nombre oficial es `Aguas_para_el_Pueblo2`).
- Mejora pequeña: `ManejadorErrores` solo traduce los errores 2627, 2601 y los de conexión. Una violación de `CHECK` (547) llega como "Ocurrió un error inesperado" y esconde la causa real (ver sección 12).
- Procedimientos que faltan: `Detalle_Proyecto` (agregar un usuario a un proyecto y listar los usuarios de un proyecto, tarjeta 17), `Configuracion` y los de las tarjetas 17, 18 y 24.
- Tarjeta 22 (permisos): ampliar `Permisos` con los permisos por caso de uso y hacer que los módulos lo usen (hoy `ProveedorNegocio`, `CategoriaNegocio` y `UsuarioNegocio` validan por su cuenta).
- Antes de la entrega final: eliminar los usuarios de prueba y crear el primer Gerente real.
- Actualizar los paquetes NuGet para quitar las advertencias `NU1902` y `NU1903`.
- Opcional: quitar `using System.Windows.Media;` de los `.xaml.cs` de los módulos si ya no se usa (quedó de cuando cada pantalla pintaba su mensaje).
- Opcional: activar la protección de la rama `main` si el plan de GitHub lo permite.

## 10. Cómo arrancar un chat nuevo con Claude

Adjuntar o pegar este `CONTEXTO.md` y decir, por ejemplo: "Lee `CONTEXTO.md`. Hoy empezamos la semana 2" o "Hoy toca la tarjeta 19 (proyectos)". Claude debe seguir las reglas de las secciones 3, 4, 5 y 7, programar con el patrón y el estilo de código de la sección 3 (usando `Validador` y copiando `frmProveedores` para las pantallas), y leer las secciones 11 y 12. Si el trabajo toca la base de datos, adjuntar también los scripts de `BaseDeDatos/` (Claude no ve el repositorio por sí solo). Si el trabajo es continuar un módulo o depende de archivos existentes (por ejemplo `AuditoriaNegocio.cs`, `Permisos.cs`, `Validador.cs`), adjuntar esos archivos (Claude no debe adivinar el contenido). Si se pide una pantalla nueva, adjuntar `frmProveedores.xaml` y `.xaml.cs` como modelo.

## 11. Notas para Claude sobre cómo trabajar con Gustavo

- Responder en español, paso a paso y explicando para qué sirve cada cosa. Gustavo es principiante en Git y Visual Studio; no dar por sabidos los menús ni los nombres de las ventanas. Usa Visual Studio 2026 en español y suele mandar capturas de pantalla.
- Cuando se pida código, dar el nombre exacto del archivo y en qué proyecto va. Para archivos XAML y de configuración, dar el **archivo completo** y no fragmentos. Un fragmento de `App.xaml` sin el `>` final rompió la compilación una vez. Gustavo prefiere recibir el código **en el chat** (para copiarlo y pegarlo), no como archivo adjunto.
- Antes de pegar código nuevo, recordarle crear la rama de la tarjeta (ya se ha olvidado más de una vez de hacerlo; se arregla con *Nueva rama* trayendo los cambios).
- Al pegar un XAML en Visual Studio: hacer clic dentro del panel de código, Ctrl+A y Supr, y comprobar que el archivo quedó en blanco antes de pegar. Si salen decenas de errores `CS0103` ("el nombre no existe") suele ser un solo error en el XAML o archivos generados viejos: se arregla recompilando, o borrando las carpetas `bin` y `obj` con Visual Studio cerrado. Los errores de `frmLogin.xaml.cs` aparecen en cascada cuando otro XAML está roto.
- Claude no puede compilar C# en su entorno ni ve el repositorio. El código se comprueba al compilar en Visual Studio (Ctrl+Mayús+B); si falla, Gustavo pega el error (el primero de la lista) y se corrige. Si hace falta ver un archivo existente, pedírselo en lugar de adivinar.
- Respetar los estándares de la sección 3 (nombres en español sin tildes ni ñ, prefijos de controles, estados en `Estados`, textos de auditoría en un solo lugar, módulos como `UserControl`). En los textos que ve el usuario sí van tildes y eñes.
- **Escribir todo el código nuevo en el estilo simple de la sección 3** (una variable por paso, `if/else`, `new` con asignaciones línea por línea; sin `?:`, `??`, `as`, lambdas ni LINQ), aunque salga más largo. Si Gustavo pregunta por una construcción "rara", explicarla con un ejemplo corto antes de seguir.
- **Claude no puede compilar WPF ni C#.** Con XAML nuevo, comprobar a mano que cada `x:Name` coincida con el `.xaml.cs`, que cada recurso (`StaticResource`) exista en `Colores.xaml` o `Estilos.xaml`, y que cada evento tenga su método. Gustavo compila y pega el primer error.
- Nada de lógica de validación nueva dentro de una pantalla: va en `Validador` o en el `...Negocio`.
- No cambiar código que ya funciona si Gustavo no lo pidió. Todo `main` ya está en el estilo simple; los cambios nuevos se hacen en rama aparte.
- Para preguntas de comprensión, existe la guía por capas (`Guia_de_codigo.docx`): si Gustavo pide explicar una instrucción, remitirse a ella y ampliar con un ejemplo.
- Cuando Gustavo pregunte por el uso de IA en el proyecto, responder con honestidad (sección 12, punto 8).
- Gustavo es QA: al terminar un módulo conviene darle una tabla de casos de prueba con el resultado esperado.
- Para cualquier dato de la base, usar solo procedimientos almacenados; si falta uno, proponerlo como procedimiento nuevo en el archivo de la semana que corresponda.
- No subir al repositorio contraseñas ni cadenas de conexión reales. Los hashes y usuarios de prueba son solo para uso local.
- No inventar permisos: los permisos por perfil están en la sección 5. Lo que no esté ahí se pregunta a Gustavo.
- Decisiones ya tomadas que no hay que volver a discutir: base `Aguas_para_el_Pueblo2`; .NET 10 con Visual Studio 2026; contraseñas con BCrypt generadas en Negocio; estados como texto con `CHECK` y radio buttons; sin consultas SQL en el código; sin tabla de inicios de sesión (se usa `Auditoria`); `Configuracion` con una sola fila y solo `UPDATE`; menú lateral con los módulos dentro de la ventana principal (los módulos son `UserControl`, solo `frmLogin` y `frmPrincipal` son `Window`); el Gerente es el único que gestiona usuarios; el primer usuario real es un Gerente; categorías y proveedores no los ve el Administrador; "eliminar" ingreso o egreso significa anular (cambiar el estado), no borrar; todo el código está en el estilo simple de la sección 3; el diseño visual (paleta azul agua con índigo del logo) ya está hecho y no se cambia sin que Gustavo lo pida; las validaciones repetidas van en `Validador`.

## 12. Lo que habría ayudado saber desde el principio, y lo que ya no hace falta

Escrito por Claude el 19 oct 2026 y actualizado el 20 oct 2026, para que el siguiente chat no repita los tropiezos.

### Lo que faltaba y habría ahorrado tiempo

1. **Las firmas exactas de los procedimientos almacenados** (nombres de parámetros, tipos, valores por defecto y columnas que devuelven). Sin eso la capa de datos se escribe a ciegas. Hoy solo están documentadas las de `Categoria` (sección 4). Para cualquier otro módulo, pedir o adjuntar el `Procedimientos_SemanaN.sql`; no adivinar. Conviene agregar al archivo la tabla de firmas de `Usuarios`, `Proveedores` y `Auditoria`.
2. **Los archivos de los que depende cada módulo nuevo**, sobre todo `AuditoriaNegocio.cs`, `NegocioException.cs`, `ManejadorErrores.cs` y `Permisos.cs`. Claude no ve el repositorio: se pregunta qué hay en lugar de suponerlo. Lo que se suponió mal (permisos, textos de auditoría) costó correcciones.
3. **Lo que se vio en clase.** El equipo conoce `if/else`, `switch`, ciclos y variables; no `?:`, `??`, `as`, lambdas ni LINQ. Gustavo lo notó y por eso existe la regla de estilo de la sección 3 y se reescribió todo `main`. Desde el primer archivo hay que escribir en ese estilo. Gustavo también tiene código de un proyecto anterior de la clase (un sistema de hotel en WinForms con DataSet y TableAdapter): **WPF no usa eso** y aquí no hay SQL en el código, así que no se reutiliza tal cual; lo que sí se aprovecha es la idea de `SqlConnection`/`SqlCommand`, que es lo que usa la capa de Datos.
4. **Quién programa de verdad.** El plan de la sección 6 asigna tarjetas a cuatro personas, pero casi todo lo de la semana 1 lo programó Gustavo (con Claude). Se pidió a Daniel la tarjeta 14 y su versión no sirvió. Antes de armar tareas para otros, preguntar a Gustavo quién las va a hacer y cómo les fue con las anteriores.
5. **Gustavo también trabaja en la base de datos**, aunque en el plan figure Jari. Por eso él prueba los procedimientos en SQL Server Management Studio. Cuando algo falla, primero se prueba el procedimiento solo en SSMS (así se demostró que los de categorías estaban bien) y después se revisa el C#.
6. **Claude puede leer y actualizar el Trello del proyecto** si el conector de Trello está activo (tablero https://trello.com/b/8qMdvsbP). Se usó el 19 oct para mover las tarjetas a Hecho y marcar las casillas. Cada tarjeta tiene una lista "Criterios de aceptación" que sirve como casos de QA.
7. **Cómo trabaja Gustavo en la práctica:** pega los archivos completos en el chat y manda capturas de pantalla de los errores; quiere el código **en el chat**, no como archivo adjunto; pregunta el porqué de lo que no entiende (el `throw`, `private readonly`, las clases hijas) y le sirve una explicación con ejemplo. Le molesta que se cambie código que ya funciona sin necesidad.
8. **Uso de IA en el proyecto.** Gustavo ha preguntado si se nota. La respuesta que se le dio, y que se mantiene: sí puede notarse (comentarios muy uniformes, construcciones que no vieron en clase, orden poco habitual en un grupo); lo más importante es revisar el reglamento de la materia sobre el uso de IA, poder explicar cada archivo con sus palabras y mostrar su trabajo real (QA, revisión de Pull Requests, decisiones de permisos). Claude no ayuda a ocultar el uso de IA; sí ayuda a que Gustavo entienda el código (por eso existe `Guia_de_codigo.docx`, y se pueden hacer preguntas de práctica o recorridos de un caso completo). Un compañero comentó que a otro grupo le preguntaron el porcentaje de IA que usaron. **Criterios de la catedrática** (según lo que escuchó Gustavo de otro grupo): estructura en capas como se definió, código fácil de entender, estandarización, clases para validaciones que se repiten y todas las consultas en clases. El proyecto los cumple: capas WPF -> Negocio -> Datos -> Entidades, estilo simple, estándares de la sección 3, `Validador`, y consultas solo en `...Datos` mediante procedimientos almacenados. Se podían hacer cambios hasta que revisaran la semana 1.
9. **La fecha y la hora importan.** El proyecto tiene fechas fijas (12 oct - 1 nov). Preguntar o consultar la fecha actual antes de decir "esta semana".

### Errores que ya ocurrieron (para no repetirlos)

- **Permisos inventados:** se supuso que el Administrador creaba y que el Gerente solo consultaba, al revés de la realidad. La tabla de la sección 5 es la única fuente. Gustavo se preocupó mucho: cualquier permiso nuevo se confirma con él.
- **Rama olvidada:** se programó en `main` tres veces. Recordar la rama **antes** de dar el primer archivo.
- **XAML mal pegado:** produjo cascadas de decenas de errores `CS0103` y `MC3000`. Ver la sección 11 para pegar bien y para limpiar `bin` y `obj`.
- **Error confundido de nombre de archivo:** se leyó "Proveedeores" como un problema de código y era un error de lectura de Claude. Mirar el mensaje de error completo y con calma antes de proponer causas.
- **Categorías de Daniel:** el procedimiento estaba bien. La causa más probable era que el C# mandaba un `Tipo` o un `Estado` fuera de los valores del `CHECK`, y como `ManejadorErrores` no traduce el error 547 la pantalla solo decía "Ocurrió un error inesperado". Moraleja: antes de modificar un procedimiento, probarlo en SSMS con datos válidos; y cuando salga un error genérico, mirar la `InnerException`.
- **Windows y UserControl:** si el XAML dice `<UserControl>` y el `.cs` dice `: Window` (o al revés) sale CS0263. Ocurrió una vez, pero la causa real eran archivos generados viejos; se arregló recompilando.
- **Push directo a `main`:** el 19-20 oct Gustavo subió `Validador` directo a `main` (ya probado) en vez de por rama. Como funcionaba, se dejó. Si pasa con algo sin probar: **Revert** del commit desde Visual Studio (no `force push`), rehacer en rama y abrir Pull Request. Un Pull Request de una rama idéntica a `main` sale vacío.
- **Carpeta de imágenes invisible / acción de compilación:** el logo no se veía hasta poner *Acción de compilación = Recurso* (Explorador de soluciones > clic en el archivo > F4 > Propiedades de Visual Studio; no confundir con *Propiedades* de Windows). Si la carpeta no aparece: *Mostrar todos los archivos* y *Incluir en el proyecto*. Las imágenes se agregan **antes** de abrir el XAML que las usa.
- **Estilos que no se encuentran:** `StaticResource` falla si el recurso se define después de usarse. Por eso `Estilos.xaml` une `Colores.xaml` él mismo y `App.xaml` solo une `Estilos.xaml`. Para colores que cambian en tiempo de ejecución (mensaje de error/éxito) se usa `SetResourceReference`.
- **Controles demasiado altos y texto pegado arriba en la tabla:** la primera versión del diseño dejó los campos de 48 px y las celdas del `DataGrid` sin centrar. Se corrigió con campos de alto 34, `GroupBox` con menos relleno y una plantilla propia de celda (`EstiloCeldaTabla`). Mantener esas medidas en pantallas nuevas.
- **Descargar un documento de Claude Docs falló** para Gustavo: los documentos de entrega se mandan como archivo `.docx` o `.md`.

### Lo que ya no hace falta (se puede borrar o ignorar)

- `TARJETA_14_CATEGORIAS_DANIEL.md` (el documento para que la IA de Daniel programara categorías): ya no se usa. Solo vale la pena conservar su tabla de casos de prueba de categorías.
- Cualquier mención a `MainWindow`: ya no existe; lo reemplazó `frmPrincipal`.
- La nota de "reescribir `main` al estilo simple" y "el diseño visual se deja para el final": ambas están hechas.
- La tarjeta 7 "sin hacer" y la tarjeta 8 "pendiente": ya están en Hecho.
- El paso "revisar la tarjeta 14 de Daniel antes de unirla" y las instrucciones para que Daniel actualice su rama: ya no aplican. La regla general de la sección 7 (quien abre el Pull Request lo mantiene al día con `main`) sigue valiendo para todos.
- El método `Vacio()` privado y la revisión de correo repetida en cada `...Negocio`: ahora están en `Validador`.

