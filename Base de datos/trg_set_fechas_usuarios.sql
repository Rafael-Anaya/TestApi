use TestApi

--Creación de trigger para actualizar campos de control 

CREATE TRIGGER trg_set_fechas_usuarios
ON Usuarios
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Si es un INSERT, poner FechaCreacion
    UPDATE u
    SET FechaCreacion = ISNULL(u.FechaCreacion, GETDATE()), 
        FechaModificacion = GETDATE()
    FROM Usuarios u
    INNER JOIN inserted i ON u.Id = i.Id;
END;


CREATE TRIGGER trg_generar_codigo_incidencia
ON Incidencias
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE i
    SET CodigoInterno = 'INC-' + RIGHT('000000' + CAST(i.Id AS VARCHAR), 6)
    FROM Incidencias i
    INNER JOIN inserted ins ON i.Id = ins.Id;
END;


CREATE PROCEDURE sp_InsertarBitacoraIncidencia
    @IncidenciaId INT,
    @Accion VARCHAR(100),
    @EstadoAnterior VARCHAR(20),
    @EstadoNuevo VARCHAR(20),
    @Comentario VARCHAR(500),
    @UsuarioId INT
AS
BEGIN
    INSERT INTO IncidenciasBitacora (
        IncidenciaId,
        Accion,
        EstadoAnterior,
        EstadoNuevo,
        Comentario,
        UsuarioId
    )
    VALUES (
        @IncidenciaId,
        @Accion,
        @EstadoAnterior,
        @EstadoNuevo,
        @Comentario,
        @UsuarioId
    );
END;


CREATE TRIGGER trg_bitacora_incidencias
ON Incidencias
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- INSERT
    IF EXISTS(SELECT 1 FROM inserted) AND NOT EXISTS(SELECT 1 FROM deleted)
    BEGIN
        INSERT INTO IncidenciasBitacora
        SELECT 
            i.Id,
            GETDATE(),
            'Creación',
            NULL,
            i.Estado,
            'Incidencia creada',
            i.UsuarioCreacion
        FROM inserted i;
    END

    -- UPDATE
    IF EXISTS(SELECT 1 FROM inserted) AND EXISTS(SELECT 1 FROM deleted)
    BEGIN
        INSERT INTO IncidenciasBitacora
        SELECT 
            i.Id,
            GETDATE(),
            'Actualización',
            d.Estado,
            i.Estado,
            'Cambio de estado',
            i.UsuarioCreacion
        FROM inserted i
        INNER JOIN deleted d ON i.Id = d.Id;
    END

    -- DELETE
    IF EXISTS(SELECT 1 FROM deleted) AND NOT EXISTS(SELECT 1 FROM inserted)
    BEGIN
        INSERT INTO IncidenciasBitacora
        SELECT 
            d.Id,
            GETDATE(),
            'Eliminación',
            d.Estado,
            NULL,
            'Incidencia eliminada',
            d.UsuarioCreacion
        FROM deleted d;
    END
END;

