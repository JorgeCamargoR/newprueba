-- 003_seed.sql
-- Datos iniciales de catálogos y pacientes de ejemplo.

INSERT INTO tipo_documento (codigo, nombre) VALUES
  ('CC', 'Cédula de ciudadanía'),
  ('TI', 'Tarjeta de identidad'),
  ('CE', 'Cédula de extranjería'),
  ('PA', 'Pasaporte'),
  ('RC', 'Registro civil');

INSERT INTO genero (codigo, nombre) VALUES
  ('M', 'Masculino'),
  ('F', 'Femenino'),
  ('O', 'Otro');

INSERT INTO paciente
  (tipo_documento_id, numero_documento, nombre, fecha_nacimiento, correo, genero_id, direccion, telefono, activo)
VALUES
  (1, '1020304050', 'Juan Pérez',   '1990-05-12', 'juan.perez@correo.com',  1, 'Calle 10 # 20-30', '3001234567', 1),
  (1, '52123456',   'María Gómez',  '1985-11-03', 'maria.gomez@correo.com', 2, 'Carrera 5 # 8-15',  '3109876543', 1);