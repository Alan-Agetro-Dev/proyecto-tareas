-- 01_crear_tareas.sql
-- Crea la base de datos del proyecto y la tabla Tareas.
-- Se puede ejecutar varias veces sin error (revisa si ya existe antes de crear).

IF DB_ID(N'TareasDb') IS NULL
    CREATE DATABASE TareasDb;
GO

USE TareasDb;
GO

IF OBJECT_ID(N'dbo.Tareas', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tareas
    (
        -- Identificador único; SQL Server lo genera solo (1, 2, 3...)
        Id          INT IDENTITY(1,1) NOT NULL
                    CONSTRAINT PK_Tareas PRIMARY KEY,

        -- Texto de la tarea; 100 caracteres, igual que el maxlength del formulario web
        Titulo      NVARCHAR(100) NOT NULL,

        -- Fecha opcional (sin hora); NULL significa "sin fecha"
        FechaLimite DATE NULL,

        -- 0 = pendiente, 1 = completada; si no se indica, queda pendiente
        Completada  BIT NOT NULL
                    CONSTRAINT DF_Tareas_Completada DEFAULT (0)
    );
END
GO