--Trigger para el código de Solcitud: "SXXXX"
CREATE TRIGGER trg_set_cod_solicitud
ON t_solicitud
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE s
    SET cod_solicitud = 'S' + RIGHT('0000' + CAST(s.id_solicitud AS VARCHAR), 4)
    FROM t_solicitud s
    INNER JOIN inserted i ON s.id_solicitud = i.id_solicitud;
END;
