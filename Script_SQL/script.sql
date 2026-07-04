-- =====================================
-- Crear base de datos
-- =====================================
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'TimeTrack')
BEGIN
    CREATE DATABASE TimeTrack;
END
GO

USE TimeTrack;
GO

-- =====================================
-- Tabla USUARIOS
-- =====================================
CREATE TABLE Usuarios (
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) NOT NULL,
    Apellidos NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    ContrasenaHash NVARCHAR(255) NOT NULL,
    Salt NVARCHAR(255),
    Rol NVARCHAR(20) NOT NULL DEFAULT 'Empleado', -- Empleado, Resp, Admin
    FechaCreacion DATETIME2 DEFAULT SYSUTCDATETIME(),
    CodigoRecuperacion NVARCHAR(10) NULL,   -- código de un solo uso para cambiar la contraseña por email
    CodigoExpiracion DATETIME2 NULL         -- caducidad del código anterior (15 min)
);

-- =====================================
-- Tabla FICHAJES
-- =====================================
CREATE TABLE Fichajes (
    IdFichaje INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT NOT NULL,
    Fecha DATE NOT NULL,
    HoraEntrada TIME NOT NULL,
    HoraSalida TIME NULL,
    HorasTrabajadas DECIMAL(5,2) NULL,
    CierreAutomatico BIT NOT NULL DEFAULT 0, -- 1 si el sistema cerró la jornada solo por superar las 12h
    CONSTRAINT FK_Fichajes_Usuarios FOREIGN KEY (IdUsuario) 
        REFERENCES Usuarios(IdUsuario)
        ON DELETE CASCADE
);

-- =====================================
-- Tabla VACACIONES
-- =====================================
CREATE TABLE Vacaciones (
    IdVacacion INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT NOT NULL,
    FechaInicio DATE NOT NULL,
    FechaFin DATE NOT NULL,
    Estado NVARCHAR(20) NOT NULL DEFAULT 'Pendiente', -- Pendiente, Aprobada, Denegada
    CONSTRAINT FK_Vacaciones_Usuarios FOREIGN KEY (IdUsuario) 
        REFERENCES Usuarios(IdUsuario)
        ON DELETE CASCADE
);

-- =====================================
-- Tabla CONFIGURACIÓN (reservada para más adelante; ningún módulo la usa todavía)
-- =====================================
CREATE TABLE Configuracion (
    IdConfig INT IDENTITY(1,1) PRIMARY KEY,
    HorarioEntrada TIME NOT NULL DEFAULT '09:00:00',
    HorarioSalida TIME NOT NULL DEFAULT '17:00:00',
    MinutosDescanso INT NOT NULL DEFAULT 30
);

-- =====================================
-- Datos iniciales
-- =====================================

-- Usuario Admin (contraseña: Admin1234, ya hasheada con PBKDF2 igual que PasswordHelper.cs)
INSERT INTO Usuarios (Nombre, Apellidos, Email, ContrasenaHash, Salt, Rol)
VALUES ('Admin', 'Principal', 'admin@timetrack.com',
        'z4YZ1sOkwhLNU4q3GnS1eKXwVnPXKxLbs5IB+qvA1zM=',
        'TanLXG8U0hAzPsnw/km+pA==',
        'Admin');

-- Usuarios de prueba de la empresa (contraseña en texto plano: solo funciona
-- gracias a la compatibilidad temporal de AutenticacionServicio para cuentas
-- sin Salt; en cuanto alguien cambie su contraseña, queda ya hasheada)
INSERT INTO Usuarios (Nombre, Apellidos, Email, ContrasenaHash, Rol)
VALUES ('Carlos', 'Gómez', 'carlos@empresa.com', 'pass1', 'Resp');

INSERT INTO Usuarios (Nombre, Apellidos, Email, ContrasenaHash, Rol)
VALUES ('Laura', 'Pérez', 'laura@empresa.com', 'pass2', 'Empleado');

INSERT INTO Usuarios (Nombre, Apellidos, Email, ContrasenaHash, Rol)
VALUES ('Marta', 'López', 'marta@empresa.com', 'pass3', 'Resp');

INSERT INTO Usuarios (Nombre, Apellidos, Email, ContrasenaHash, Rol)
VALUES ('Andrés', 'Ruiz', 'andres@empresa.com', 'pass4', 'Empleado');
