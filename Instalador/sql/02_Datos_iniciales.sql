/* =====================================================================
   Aguas para el Pueblo - DATOS INICIALES DE LA INSTALACION
   Lo ejecuta el instalador despues del esquema. Se puede ejecutar mas de
   una vez: no duplica nada.
   - Fila unica de Configuracion.
   - Un usuario Gerente inicial:
       correo:     gerente@aguaspueblo.com
       contrasena: Admin2026*   (se guarda el hash BCrypt)
     Al entrar por primera vez conviene cambiar la contrasena (modulo Usuarios)
     y crear el resto de usuarios.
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

IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Email = 'gerente@aguaspueblo.com')
BEGIN
    INSERT INTO Usuarios (Nombre, Email, Perfil, Contrasena)
    VALUES ('Gerente', 'gerente@aguaspueblo.com', 'Gerente',
            '$2a$11$MFJLo491KC895vpuuHqpR.INQordMYRmLeYmfrOeukbtva9eFfeae');
END
GO
