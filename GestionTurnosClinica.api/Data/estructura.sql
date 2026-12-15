-- Habilitar claves foráneas en SQLite
PRAGMA foreign_keys = ON;

-- 1. Tabla de Pacientes
CREATE TABLE IF NOT EXISTS Pacientes (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre TEXT NOT NULL,
    Apellido TEXT NOT NULL,
    DNI TEXT NOT NULL UNIQUE,
    Telefono TEXT NOT NULL
);

-- 2. Tabla de Médicos
CREATE TABLE IF NOT EXISTS Medicos (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre TEXT NOT NULL,
    Apellido TEXT NOT NULL,
    DNI TEXT NOT NULL UNIQUE,
    Especialidad TEXT NOT NULL
);

-- 3. Tabla de Turnos
CREATE TABLE IF NOT EXISTS Turnos (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    IdPaciente INTEGER NOT NULL,
    IdMedico INTEGER NOT NULL,
    FechaHora TEXT NOT NULL, -- Formato ISO 8601: "YYYY-MM-DD HH:MM:SS"
    Estado TEXT NOT NULL DEFAULT 'Pendiente',
    Motivo TEXT,
    FOREIGN KEY (IdPaciente) REFERENCES Pacientes(Id) ON DELETE RESTRICT,
    FOREIGN KEY (IdMedico) REFERENCES Medicos(Id) ON DELETE RESTRICT
);

-- 4. Tabla de Usuarios (para autenticación JWT y control de roles)
CREATE TABLE IF NOT EXISTS Usuarios (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    User TEXT NOT NULL UNIQUE,
    Pass TEXT NOT NULL,
    Rol TEXT NOT NULL, -- 'Admin', 'Medico', 'Paciente'
    IdMedico INTEGER NULL,
    IdPaciente INTEGER NULL,
    FOREIGN KEY (IdMedico) REFERENCES Medicos(Id) ON DELETE SET NULL,
    FOREIGN KEY (IdPaciente) REFERENCES Pacientes(Id) ON DELETE SET NULL
);