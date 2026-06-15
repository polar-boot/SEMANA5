USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'Cuarto_MaySep2025')
	DROP DATABASE Cuarto_MaySep2025;
GO

IF EXISTS (SELECT name FROM sys.syslogins WHERE name = 'cuarto')
	DROP LOGIN [cuarto];
GO

CREATE LOGIN [cuarto] WITH PASSWORD = '123';
GO

CREATE DATABASE Cuarto_MaySep2025;
GO

USE Cuarto_MaySep2025;
GO

CREATE TABLE Roles (
	RolId INT PRIMARY KEY IDENTITY(1,1),
	Nombre VARCHAR(100) NOT NULL UNIQUE,
	Descripcion VARCHAR(500),
	Estado BIT NOT NULL DEFAULT 1
);
GO

CREATE TABLE Usuarios (
	UsuarioId INT PRIMARY KEY IDENTITY(1,1),
	Nombre VARCHAR(100) NOT NULL,
	NombreUsuario VARCHAR(50) NOT NULL UNIQUE,
	Contrasenia VARCHAR(100) NOT NULL,
	Correo VARCHAR(100) NOT NULL UNIQUE,
	Estado BIT NOT NULL DEFAULT 1
);
GO

INSERT INTO Roles (Nombre, Descripcion, Estado) VALUES
('Administrador', 'Usuario con acceso total al sistema', 1),
('Usuario', 'Usuario con acceso limitado', 1),
('Vendedor', 'Usuario encargado de ventas', 1);
GO

INSERT INTO Usuarios (Nombre, NombreUsuario, Contrasenia, Correo, Estado) VALUES
('Gabriel López', 'gabyl', '123456', 'gabriel@example.com', 1),
('Ana García', 'ana.garcia', 'pass123', 'ana@example.com', 1),
('Carlos Martín', 'carlos.martin', 'pass456', 'carlos@example.com', 1);
GO

CREATE USER [cuarto] FOR LOGIN [cuarto];
GO

GRANT SELECT, INSERT, UPDATE, DELETE ON SCHEMA::dbo TO [cuarto];
GO
