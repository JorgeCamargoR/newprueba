-- 002_crear_paciente.sql
-- Tabla de pacientes con llaves foráneas a catálogos
-- e índice único sobre tipo + número de documento.

DROP TABLE IF EXISTS paciente;   -- ⚠️ borra la tabla actual y sus datos

CREATE TABLE paciente (
  id                  INT UNSIGNED     NOT NULL AUTO_INCREMENT,
  tipo_documento_id   TINYINT UNSIGNED NOT NULL,
  numero_documento    VARCHAR(20)      NOT NULL,
  nombre              VARCHAR(150)     NOT NULL,
  fecha_nacimiento    DATE             NOT NULL,
  correo              VARCHAR(150)     NOT NULL,
  genero_id           TINYINT UNSIGNED NOT NULL,
  direccion           VARCHAR(200)     NULL,
  telefono            VARCHAR(20)      NULL,
  activo              TINYINT(1)       NOT NULL DEFAULT 1,
  fecha_creacion      DATETIME         NOT NULL DEFAULT CURRENT_TIMESTAMP,
  fecha_actualizacion DATETIME         NULL ON UPDATE CURRENT_TIMESTAMP,

  CONSTRAINT pk_paciente PRIMARY KEY (id),
  CONSTRAINT ux_paciente_documento UNIQUE (tipo_documento_id, numero_documento),
  CONSTRAINT fk_paciente_tipodoc FOREIGN KEY (tipo_documento_id) REFERENCES tipo_documento(id),
  CONSTRAINT fk_paciente_genero  FOREIGN KEY (genero_id)         REFERENCES genero(id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;