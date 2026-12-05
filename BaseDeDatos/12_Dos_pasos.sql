/* =====================================================================
   VERIFICACION EN DOS PASOS (codigo de una app autenticadora en el celular)
   Ejecutar UNA vez en SSMS sobre Aguas_para_el_Pueblo2 (seleccionar todo y F5).
   Se puede volver a ejecutar sin problema.

   - Agrega la columna Usuarios.SecretoDosPasos (clave del autenticador).
     NULL = el usuario todavia no ha configurado su celular.
   - Crea Usuarios_ObtenerSecreto y Usuarios_GuardarSecreto.
   ===================================================================== */
USE Aguas_para_el_Pueblo2;
GO

IF COL_LENGTH('dbo.Usuarios', 'SecretoDosPasos') IS NULL
BEGIN
    ALTER TABLE dbo.Usuarios ADD SecretoDosPasos VARCHAR(64) NULL;
END
GO

-- Devuelve la clave del autenticador del usuario (NULL si no la ha configurado).
-- Devuelve 0 filas si el usuario no existe.
CREATE OR ALTER PROCEDURE dbo.Usuarios_ObtenerSecreto
    @CodigoUsuario INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT SecretoDosPasos
    FROM Usuarios
    WHERE CodigoUsuario = @CodigoUsuario;
END
GO

-- Guarda la clave del autenticador. Con @Secreto = NULL se restablece
-- (el usuario la configura de nuevo en su proximo inicio de sesion).
CREATE OR ALTER PROCEDURE dbo.Usuarios_GuardarSecreto
    @CodigoUsuario INT,
    @Secreto       VARCHAR(64) = NULL
AS
BEGIN
    UPDATE Usuarios
    SET SecretoDosPasos = @Secreto
    WHERE CodigoUsuario = @CodigoUsuario;
END
GO
