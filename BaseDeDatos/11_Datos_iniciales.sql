/* =====================================================================
   Aguas para el Pueblo - DATOS INICIALES (solo desarrollo / pruebas)
   Ejecutar DESPUES de Aguas_para_el_Pueblo_FINAL.sql (que solo trae el esquema).
   - Fila unica de Configuracion (sin ella la pantalla de configuracion falla).
   - Tres usuarios de prueba, uno por perfil. Contrasena de los tres: Admin2026*
     (en la base se guarda el hash BCrypt, no la contrasena).
   Se puede ejecutar mas de una vez: no duplica nada.
   Antes de la entrega final se eliminan y se crea el Gerente real.
   ===================================================================== */
USE Aguas_para_el_Pueblo2;
GO

IF NOT EXISTS (SELECT 1 FROM Configuracion)
BEGIN
    INSERT INTO Configuracion
        (NombreCompania, Moneda, ZonaHoraria, FormatoFecha, FormatoNumero, VerificacionDosPasos)
    VALUES
        ('Agua para el Pueblo', 'HNL', 'Central America Standard Time', 'dd/MM/yyyy', '#,##0.00', 0);
END
GO

IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Email = 'admin@prueba.com')
    INSERT INTO Usuarios (Nombre, Email, Perfil, Contrasena)
    VALUES ('Administrador de Prueba', 'admin@prueba.com', 'Administrador',
            '$2a$11$MFJLo491KC895vpuuHqpR.INQordMYRmLeYmfrOeukbtva9eFfeae');

IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Email = 'gerente@prueba.com')
    INSERT INTO Usuarios (Nombre, Email, Perfil, Contrasena)
    VALUES ('Gerente de Prueba', 'gerente@prueba.com', 'Gerente',
            '$2a$11$MFJLo491KC895vpuuHqpR.INQordMYRmLeYmfrOeukbtva9eFfeae');

IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Email = 'contador@prueba.com')
    INSERT INTO Usuarios (Nombre, Email, Perfil, Contrasena)
    VALUES ('Contador de Prueba', 'contador@prueba.com', 'Contador',
            '$2a$11$MFJLo491KC895vpuuHqpR.INQordMYRmLeYmfrOeukbtva9eFfeae');
GO

SELECT CodigoUsuario, Nombre, Email, Perfil, Estado FROM Usuarios;
GO
