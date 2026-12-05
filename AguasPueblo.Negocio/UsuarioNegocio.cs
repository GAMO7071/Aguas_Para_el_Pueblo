using AguasPueblo.Datos;
using AguasPueblo.Entidades;

namespace AguasPueblo.Negocio;

/// <summary>
/// Reglas de negocio de los usuarios y del inicio de sesión (CU-01 a CU-05).
/// </summary>
public class UsuarioNegocio
{
    private readonly UsuarioDatos _usuarioDatos = new UsuarioDatos();
    private readonly AuditoriaNegocio _auditoria = new AuditoriaNegocio();

    // CU-01 Iniciar sesión. Devuelve el usuario o lanza NegocioException con el mensaje a mostrar.
    /// <summary>
    /// Valida correo y contraseña (BCrypt) y que el usuario esté Activo; guarda la sesión y audita el inicio.
    /// </summary>
    /// <param name="email">Correo electrónico.</param>
    /// <param name="contrasena">Contraseña escrita por el usuario.</param>
    /// <returns>Resultado de la operación.</returns>
    public Usuario IniciarSesion(string email, string contrasena)
    {
        email = email.Trim();

        if (email.Length == 0 || contrasena.Length == 0)
        {
            throw new NegocioException("Ingrese su correo y su contraseña.");
        }

        Usuario? usuario;
        try
        {
            usuario = _usuarioDatos.ObtenerParaLogin(email);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        // Mismo mensaje si el correo no existe o si la contraseña falla,
        // para no revelar qué correos están registrados.
        if (usuario == null)
        {
            throw new NegocioException("Correo o contraseña incorrectos.");
        }

        bool contrasenaCorrecta = ContrasenaValida(contrasena, usuario.Contrasena);
        if (!contrasenaCorrecta)
        {
            throw new NegocioException("Correo o contraseña incorrectos.");
        }

        if (usuario.Estado != Estados.Activo)
        {
            throw new NegocioException("Su usuario está inactivo. Comuníquese con el administrador.");
        }

        usuario.Contrasena = string.Empty; // el hash no se queda en memoria

        _auditoria.Registrar(usuario.CodigoUsuario,
            AuditoriaNegocio.Acciones.InicioSesion,
            AuditoriaNegocio.Modulos.Acceso);

        Sesion.Iniciar(usuario);
        return usuario;
    }

    // CU-02 Crear usuario. La contraseña llega en texto y aquí se convierte en hash BCrypt.
    // Devuelve el código nuevo.
    /// <summary>
    /// Valida los datos del usuario, aplica las reglas de negocio y lo registra. Se audita la acción.
    /// </summary>
    /// <param name="usuario">Usuario.</param>
    /// <param name="contrasena">Contraseña escrita por el usuario.</param>
    /// <returns>Código generado para el registro nuevo.</returns>
    public int Insertar(Usuario usuario, string contrasena)
    {
        Usuario actual = ValidarGestion();
        Usuario limpio = ValidarYLimpiar(usuario);

        if (string.IsNullOrEmpty(contrasena))
        {
            throw new NegocioException("Ingrese una contraseña.");
        }

        string hash = ValidarYHashear(contrasena);

        int codigo;
        try
        {
            codigo = _usuarioDatos.Insertar(limpio, hash);
        }
        catch (DatosException ex)
        {
            throw Traducir(ex);
        }

        _auditoria.Registrar(actual.CodigoUsuario,
            AuditoriaNegocio.Acciones.CrearUsuario,
            AuditoriaNegocio.Modulos.Usuarios);

        return codigo;
    }

    // CU-03 Modificar usuario. Si la contraseña viene vacía, no se cambia.
    /// <summary>
    /// Valida y guarda los cambios del usuario. Se audita la acción.
    /// </summary>
    /// <param name="usuario">Usuario.</param>
    /// <param name="contrasena">Contraseña escrita por el usuario.</param>
    public void Modificar(Usuario usuario, string contrasena)
    {
        Usuario actual = ValidarGestion();

        if (usuario.CodigoUsuario <= 0)
        {
            throw new NegocioException("Seleccione un usuario para modificar.");
        }

        Usuario limpio = ValidarYLimpiar(usuario);
        limpio.CodigoUsuario = usuario.CodigoUsuario;

        if (limpio.CodigoUsuario == actual.CodigoUsuario && limpio.Perfil != actual.Perfil)
        {
            throw new NegocioException("No puede cambiar su propio perfil.");
        }

        string? hash = null;
        if (!string.IsNullOrEmpty(contrasena))
        {
            hash = ValidarYHashear(contrasena);
        }

        int filas;
        try
        {
            filas = _usuarioDatos.Modificar(limpio, hash);
        }
        catch (DatosException ex)
        {
            throw Traducir(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El usuario ya no existe.");
        }

        _auditoria.Registrar(actual.CodigoUsuario,
            AuditoriaNegocio.Acciones.ModificarUsuario,
            AuditoriaNegocio.Modulos.Usuarios);
    }

    // CU-04 Desactivar usuario (o reactivarlo, según el estado que reciba).
    /// <summary>
    /// Cambia el estado del usuario (Activo, Inactivo o Finalizado) tras comprobar las reglas. Se audita la acción.
    /// </summary>
    /// <param name="codigoUsuario">Código del usuario.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    public void CambiarEstado(int codigoUsuario, string estado)
    {
        Usuario actual = ValidarGestion();

        if (estado != Estados.Activo && estado != Estados.Inactivo)
        {
            throw new NegocioException("El estado indicado no es válido.");
        }

        if (codigoUsuario == actual.CodigoUsuario && estado == Estados.Inactivo)
        {
            throw new NegocioException("No puede desactivar su propio usuario.");
        }

        int filas;
        try
        {
            filas = _usuarioDatos.CambiarEstado(codigoUsuario, estado);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }

        if (filas == 0)
        {
            throw new NegocioException("El usuario ya no existe.");
        }

        string accion;
        if (estado == Estados.Activo)
        {
            accion = AuditoriaNegocio.Acciones.ReactivarUsuario;
        }
        else
        {
            accion = AuditoriaNegocio.Acciones.DesactivarUsuario;
        }

        _auditoria.Registrar(actual.CodigoUsuario, accion, AuditoriaNegocio.Modulos.Usuarios);
    }

    // CU-05 Consultar usuarios. Consultar no se audita.
    /// <summary>
    /// Lista los usuarios según los filtros; los filtros se limpian antes de consultar.
    /// </summary>
    /// <param name="texto">Texto a buscar; vacío para no filtrar.</param>
    /// <param name="perfil">Perfil del usuario.</param>
    /// <param name="estado">Estado a filtrar o a asignar (Activo, Inactivo o Finalizado).</param>
    /// <returns>Lista de resultados (vacía si no hay).</returns>
    public List<Usuario> Listar(string? texto, string? perfil, string? estado)
    {
        ValidarConsulta();

        string? textoLimpio = Validador.Vacio(texto);
        string? perfilLimpio = Validador.Vacio(perfil);
        string? estadoLimpio = Validador.Vacio(estado);

        try
        {
            return _usuarioDatos.Listar(textoLimpio, perfilLimpio, estadoLimpio);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    /// <summary>
    /// Obtiene el usuario por su código.
    /// </summary>
    /// <param name="codigoUsuario">Código del usuario.</param>
    /// <returns>El registro encontrado, o null si no existe.</returns>
    public Usuario? ObtenerPorCodigo(int codigoUsuario)
    {
        ValidarConsulta();

        try
        {
            return _usuarioDatos.ObtenerPorCodigo(codigoUsuario);
        }
        catch (DatosException ex)
        {
            throw NegocioException.Desde(ex);
        }
    }

    // Compara la contraseña escrita con el hash guardado.
    private static bool ContrasenaValida(string contrasena, string hash)
    {
        try
        {
            bool coincide = BCrypt.Net.BCrypt.Verify(contrasena, hash);
            return coincide;
        }
        catch (Exception)
        {
            // Un hash con formato inválido cuenta como contraseña incorrecta.
            return false;
        }
    }

    // Solo el Gerente y el Administrador gestionan usuarios. Devuelve el usuario de la sesión.
    private static Usuario ValidarGestion()
    {
        Usuario? actual = Sesion.UsuarioActual;

        if (actual == null)
        {
            throw new NegocioException("No tiene permiso para gestionar usuarios.");
        }

        bool puede = Permisos.PuedeGestionarUsuarios(actual.Perfil);
        if (!puede)
        {
            throw new NegocioException("No tiene permiso para gestionar usuarios.");
        }

        return actual;
    }

    // Los tres perfiles pueden consultar usuarios.
    private static void ValidarConsulta()
    {
        Usuario? actual = Sesion.UsuarioActual;

        if (actual == null)
        {
            throw new NegocioException("No tiene permiso para consultar usuarios.");
        }

        bool puede = Permisos.PuedeVer(actual.Perfil, OpcionMenu.Usuarios);
        if (!puede)
        {
            throw new NegocioException("No tiene permiso para consultar usuarios.");
        }
    }

    // Valida los datos y devuelve una copia limpia (sin espacios sobrantes).
    private static Usuario ValidarYLimpiar(Usuario usuario)
    {
        string nombre = Validador.NombrePersona(usuario.Nombre,
            "Ingrese el nombre del usuario.", 100,
            "El nombre no puede tener más de 100 caracteres.");

        string email = Validador.CorreoObligatorio(usuario.Email,
            "Ingrese el correo del usuario.");

        string perfil = "";
        if (usuario.Perfil != null)
        {
            perfil = usuario.Perfil.Trim();
        }
        if (perfil != Perfiles.Gerente && perfil != Perfiles.Contador && perfil != Perfiles.Administrador)
        {
            throw new NegocioException("Seleccione un perfil válido.");
        }

        Usuario limpio = new Usuario();
        limpio.Nombre = nombre;
        limpio.Email = email;
        limpio.Perfil = perfil;
        return limpio;
    }

    // Valida la contraseña (largo y que no sea solo espacios) y devuelve su hash BCrypt.
    private static string ValidarYHashear(string contrasena)
    {
        Validador.Contrasena(contrasena);

        string hash = BCrypt.Net.BCrypt.HashPassword(contrasena);
        return hash;
    }

    // En usuarios lo único repetible que la base rechaza es el correo.
    private static NegocioException Traducir(DatosException ex)
    {
        if (ex.Tipo == TipoErrorDatos.Duplicado)
        {
            return new NegocioException("Ya existe un usuario con ese correo.", ex);
        }
        return NegocioException.Desde(ex);
    }
}