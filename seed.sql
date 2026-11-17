-- ============================================================
-- SEMILLA DE DATOS PARA LA BASE DE DATOS
-- ============================================================

-- 1. Usuario único (Admin)
-- Nota: la contraseña está en texto plano solo como ejemplo.
-- En producción deberías almacenar un hash (ej. bcrypt, SHA-256 con salt).
INSERT INTO Usuarios (nombre_usuario, contrasena, rol)
VALUES ('admin', 'admin123', 'Admin');

-- ============================================================
-- 2. PRODUCTOS (tabla principal)
-- ============================================================
-- categoria: 'Camara' | 'Llanta'
-- tipo_vehiculo: 'Motocicleta' | 'Bicicleta' | 'Carro'

INSERT INTO productos (categoria, tipo_vehiculo) VALUES
-- Cámaras
('Camara', 'Motocicleta'),   -- id 1
('Camara', 'Motocicleta'),   -- id 2
('Camara', 'Bicicleta'),     -- id 3
('Camara', 'Bicicleta'),     -- id 4
-- Llantas
('Llanta', 'Motocicleta'),   -- id 5
('Llanta', 'Motocicleta'),   -- id 6
('Llanta', 'Carro'),         -- id 7
('Llanta', 'Carro'),         -- id 8
('Llanta', 'Bicicleta'),     -- id 9
('Llanta', 'Bicicleta');     -- id 10

-- ============================================================
-- 3. CÁMARAS PARA MOTOCICLETA
-- ============================================================
INSERT INTO camaras_motocicleta (producto_id, marca, tamano) VALUES
                                                                 (1, 'Michelin', '2.75-17'),
                                                                 (2, 'Pirelli',  '3.00-18');

-- ============================================================
-- 4. CÁMARAS PARA BICICLETA
-- ============================================================
INSERT INTO camaras_bicicleta (producto_id, marca, tamano) VALUES
                                                               (3, 'CST',     '26x1.95'),
                                                               (4, 'Kenda',   '29x2.10');

-- ============================================================
-- 5. LLANTAS PARA MOTOCICLETA
-- ============================================================
INSERT INTO llantas_motocicleta (producto_id, marca, tamano, numero_capas, modelo) VALUES
                                                                                       (5, 'Michelin', '90/90-18', '4', 'Pilot Street'),
                                                                                       (6, 'Pirelli',  '110/80-17', '6', 'Angel City');

-- ============================================================
-- 6. LLANTAS PARA CARRO
-- ============================================================
INSERT INTO llantas_carro (producto_id, marca, tamano, capacidad_maxima, psi) VALUES
                                                                                  (7, 'Bridgestone', '185/65R15', '560 kg', 32),
                                                                                  (8, 'Goodyear',    '205/55R16', '615 kg', 35);

-- ============================================================
-- 7. LLANTAS PARA BICICLETA
-- ============================================================
INSERT INTO llantas_bicicleta (producto_id, marca, tipo, medida) VALUES
                                                                     (9,  'Maxxis',  'Circular', '26x2.10'),
                                                                     (10, 'Schwalbe', 'Cuadrado', '29x2.25');