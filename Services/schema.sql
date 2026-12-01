-- 1. Tabla principal
CREATE TABLE IF NOT EXISTS productos (
                                         id INTEGER PRIMARY KEY AUTOINCREMENT,
                                         categoria VARCHAR,
                                         tipo_vehiculo VARCHAR
);

-- 2. Cámaras para motocicleta
CREATE TABLE IF NOT EXISTS camaras_motocicleta (
                                                   id INTEGER PRIMARY KEY AUTOINCREMENT,
                                                   producto_id INTEGER,
                                                   marca VARCHAR,
                                                   tamano VARCHAR,
                                                   precio REAL NOT NULL DEFAULT 0,
                                                   FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 3. Cámaras para bicicleta
CREATE TABLE IF NOT EXISTS camaras_bicicleta (
                                                 id INTEGER PRIMARY KEY AUTOINCREMENT,
                                                 producto_id INTEGER,
                                                 marca VARCHAR,
                                                 tamano VARCHAR,
                                                 precio REAL NOT NULL DEFAULT 0,
                                                 FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 4. Llantas para motocicleta
CREATE TABLE IF NOT EXISTS llantas_motocicleta (
                                                   id INTEGER PRIMARY KEY AUTOINCREMENT,
                                                   producto_id INTEGER,
                                                   marca VARCHAR,
                                                   tamano VARCHAR,
                                                   numero_capas VARCHAR,
                                                   modelo VARCHAR,
                                                   precio REAL NOT NULL DEFAULT 0,
                                                   FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 5. Llantas para carro
CREATE TABLE IF NOT EXISTS llantas_carro (
                                             id INTEGER PRIMARY KEY AUTOINCREMENT,
                                             producto_id INTEGER,
                                             marca VARCHAR,
                                             tamano VARCHAR,
                                             capacidad_maxima VARCHAR,
                                             psi INTEGER,
                                             precio REAL NOT NULL DEFAULT 0,
                                             FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 6. Llantas para bicicleta
CREATE TABLE IF NOT EXISTS llantas_bicicleta (
                                                 id INTEGER PRIMARY KEY AUTOINCREMENT,
                                                 producto_id INTEGER,
                                                 marca VARCHAR,
                                                 tipo VARCHAR CHECK (tipo IN ('Circular', 'Cuadrado')),
                                                 medida VARCHAR,
                                                 precio REAL NOT NULL DEFAULT 0,
                                                 FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 7. Tabla de Usuarios (Admin y Vendedor)
CREATE TABLE IF NOT EXISTS Usuarios (
                                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                                        nombre_usuario VARCHAR NOT NULL UNIQUE, -- El UNIQUE evita que haya dos usuarios con el mismo nombre
                                        contrasena VARCHAR NOT NULL,
                                        rol VARCHAR NOT NULL CHECK (rol IN ('Admin', 'Vendedor')) -- Solo permite estos dos roles
);
