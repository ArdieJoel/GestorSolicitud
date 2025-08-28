CREATE DATABASE cmac_ica_gestor_solicitud_db
GO
USE cmac_ica_gestor_solicitud_db
GO

CREATE TABLE m_usuario (
	id_usuario INT IDENTITY(1,1) PRIMARY KEY,
	desc_nombre_usuario VARCHAR	(50) NOT NULL UNIQUE,
	desc_contrasenia VARCHAR (MAX) NOT NULL
)
GO

CREATE TABLE t_solicitud(
	id_solicitud INT IDENTITY(1,1) PRIMARY KEY,
	fec_registro DATETIME NOT NULL DEFAULT GETDATE(),
	id_usuario_registro INT NOT NULL,
	cod_solicitud CHAR (5) NULL,
	desc_detalle VARCHAR(MAX),
	flg_modificado BIT NOT NULL DEFAULT 0,
	fec_modificacion DATETIME NULL,
	fec_eliminacion DATETIME NULL,
	desc_motivo_eliminacion VARCHAR(500) NULL,
	id_usuario_eliminacion INT NULL,
	flg_estado BIT NOT NULL DEFAULT 1
)
GO


ALTER TABLE t_solicitud
ADD CONSTRAINT fk_m_usuario_t_solicitud_id_usuario_registro
FOREIGN KEY (id_usuario_registro) REFERENCES m_usuario(id_usuario)

ALTER TABLE t_solicitud
ADD CONSTRAINT fk_m_usuario_t_solicitud_id_usuario_eliminacion
FOREIGN KEY (id_usuario_eliminacion) REFERENCES m_usuario(id_usuario)
