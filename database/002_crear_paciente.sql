CREATE TABLE paciente
  ADD documento VARCHAR(20) NOT NULL,
  ADD nombre VARCHAR(150) NOT NULL,
  ADD tipo_documento_id TINYINT UNSIGNED NOT NULL DEFAULT 1 AFTER id,
  ADD fecha_nacimiento DATE NOT NULL DEFAULT '1900-01-01',
  ADD correo     VARCHAR(150) NOT NULL DEFAULT '',
  ADD genero_id  TINYINT UNSIGNED NOT NULL DEFAULT 1,
  ADD direccion  VARCHAR(200) NULL,
  ADD telefono   VARCHAR(20)  NULL,
  ADD activo     TINYINT(1)   NOT NULL DEFAULT 1,
  ADD fecha_creacion DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  ADD CONSTRAINT fk_paciente_tipodoc FOREIGN KEY (tipo_documento_id) REFERENCES tipo_documento(id),
  ADD CONSTRAINT fk_paciente_genero  FOREIGN KEY (genero_id)         REFERENCES genero(id),
  ADD UNIQUE INDEX ux_paciente_documento (tipo_documento_id, documento);