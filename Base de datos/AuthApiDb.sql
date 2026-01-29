CREATE DATABASE TestApi 

Use TestApi


--Creación de tabla de Usuarios

CREATE TABLE Usuarios (
    Id                INT IDENTITY PRIMARY KEY, 
    Nombres           VARCHAR(100) NOT NULL,
    Apellidos         VARCHAR(100) NOT NULL,
    FechaNacimiento   DATE NOT NULL,
    Direccion         VARCHAR(255) NOT NULL,
    Password          VARCHAR(120) NOT NULL,
    Telefono          VARCHAR(20) NOT NULL,
    Email             VARCHAR(150) NOT NULL UNIQUE,
    Estado            VARCHAR(1) NOT NULL DEFAULT 'A',
    FechaCreacion     DATE NOT NULL DEFAULT GETDATE(),
    FechaModificacion DATE NULL,
    
    CONSTRAINT chk_estado CHECK (Estado IN ('A', 'I'))
);

-- Inserción del primer usuario por defecto
INSERT INTO Usuarios (
    Nombres,
    Apellidos,
    FechaNacimiento,
    Direccion,
    Password,
    Telefono,
    Email,
    FechaCreacion
)
VALUES (
    'Administrador',             -- Nombres
    'Sistema',                   -- Apellidos
    '1990-01-01',                -- FechaNacimiento
    'Dirección del Admin',       -- Direccion
    '5997441171671814138679518223612922947249451091219013990156237151069920112283178',-- Password (Admin123) 
    '71727374',                 -- Telefono
    'admin@authapi.com',         -- Email
    GETDATE()
);

CREATE TABLE CatSeveridad (
    Id INT IDENTITY PRIMARY KEY,
    Nombre VARCHAR(20) NOT NULL UNIQUE
);

INSERT INTO CatSeveridad (Nombre)
VALUES ('Baja'), ('Media'), ('Alta'), ('Crítica');


CREATE TABLE CatCategorias (
    Id INT IDENTITY PRIMARY KEY,
    Nombre VARCHAR(50) NOT NULL UNIQUE,
    Estado VARCHAR(1) DEFAULT 'A'
);

INSERT INTO CatCategorias (Nombre)
VALUES ('Mantenimiento'), ('TI'), ('Red'), ('Seguridad');

CREATE TABLE Incidencias (
    Id INT IDENTITY PRIMARY KEY,
    CodigoInterno VARCHAR(20) NULL,
    Titulo VARCHAR(150) NOT NULL,
    Descripcion VARCHAR(500) NOT NULL,
    CategoriaId INT NOT NULL,
    SeveridadId INT NOT NULL,
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),
    Estado VARCHAR(20) NOT NULL DEFAULT 'Pendiente',
    UsuarioCreacion INT NOT NULL,


    ALTER TABLE Incidencias ADD CONSTRAINT chk_estado_incidencia
    CHECK (Estado IN ('Pendiente','En Proceso','En Espera','Resuelto','Cerrado','Eliminado'))


    CONSTRAINT fk_categoria FOREIGN KEY (CategoriaId)
        REFERENCES CatCategorias(Id),

    CONSTRAINT fk_severidad FOREIGN KEY (SeveridadId)
        REFERENCES CatSeveridad(Id),

    CONSTRAINT fk_usuario FOREIGN KEY (UsuarioCreacion)
        REFERENCES Usuarios(Id),

    CONSTRAINT chk_descripcion_len CHECK (LEN(Descripcion) >= 10)
);


CREATE TABLE IncidenciasBitacora (
    Id INT IDENTITY PRIMARY KEY,
    IncidenciaId INT NOT NULL,
    FechaAccion DATETIME DEFAULT GETDATE(),
    Accion VARCHAR(100) NOT NULL,
    EstadoAnterior VARCHAR(20),
    EstadoNuevo VARCHAR(20),
    Comentario VARCHAR(500),
    UsuarioId INT NOT NULL,

    CONSTRAINT fk_bitacora_incidencia FOREIGN KEY (IncidenciaId)
        REFERENCES Incidencias(Id),

    CONSTRAINT fk_bitacora_usuario FOREIGN KEY (UsuarioId)
        REFERENCES Usuarios(Id)
);


select * from IncidenciasBitacora