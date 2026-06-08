-- =============================================
-- Script: Crear base de datos EmpleadosAPI_DB
-- Para usar con el proyecto WebAPI (Database First)
-- Jacobo Agudelo Bustamante
-- =============================================

USE master;
GO

-- Crear la base de datos si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'EmpleadosAPI_DB')
BEGIN
    CREATE DATABASE EmpleadosAPI_DB;
END
GO

USE EmpleadosAPI_DB;
GO

-- Crear tabla Empleados
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Empleados' AND xtype='U')
BEGIN
    CREATE TABLE Empleados (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        NombreCompleto  NVARCHAR(100) NOT NULL,
        Cargo           NVARCHAR(50)  NOT NULL,
        FechaIngreso    DATETIME      NOT NULL,
        Activo          BIT           NOT NULL DEFAULT 1
    );
END
GO

-- Datos de prueba
INSERT INTO Empleados (NombreCompleto, Cargo, FechaIngreso, Activo) VALUES
('Ana García López',      'Desarrolladora Senior', '2020-03-15', 1),
('Carlos Martínez Ruiz',  'Analista de Sistemas',  '2019-07-01', 1),
('Laura Pérez Torres',    'Diseñadora UX',         '2021-01-10', 0),
('Andrés Gómez Herrera',  'Gerente de Proyecto',   '2018-05-20', 1),
('Sofía Ramírez Castro',  'QA Engineer',           '2022-08-01', 1);
GO

PRINT 'Base de datos EmpleadosAPI_DB creada exitosamente.';
