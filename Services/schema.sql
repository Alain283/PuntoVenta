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
                                                   codigo VARCHAR NOT NULL DEFAULT '',
                                                   marca VARCHAR,
                                                   tamano VARCHAR,
                                                   precio REAL NOT NULL DEFAULT 0,
                                                   stock INTEGER NOT NULL DEFAULT 1,
                                                   imagen VARCHAR NOT NULL DEFAULT '',
                                                   FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 3. Cámaras para bicicleta
CREATE TABLE IF NOT EXISTS camaras_bicicleta (
                                                 id INTEGER PRIMARY KEY AUTOINCREMENT,
                                                 producto_id INTEGER,
                                                 codigo VARCHAR NOT NULL DEFAULT '',
                                                 marca VARCHAR,
                                                 tamano VARCHAR,
                                                 precio REAL NOT NULL DEFAULT 0,
                                                 stock INTEGER NOT NULL DEFAULT 1,
                                                 imagen VARCHAR NOT NULL DEFAULT '',
                                                 FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 4. Llantas para motocicleta
CREATE TABLE IF NOT EXISTS llantas_motocicleta (
                                                   id INTEGER PRIMARY KEY AUTOINCREMENT,
                                                   producto_id INTEGER,
                                                   codigo VARCHAR NOT NULL DEFAULT '',
                                                   marca VARCHAR,
                                                   tamano VARCHAR,
                                                   numero_capas VARCHAR,
                                                   modelo VARCHAR,
                                                   precio REAL NOT NULL DEFAULT 0,
                                                   stock INTEGER NOT NULL DEFAULT 1,
                                                   imagen VARCHAR NOT NULL DEFAULT '',
                                                   FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 5. Llantas para carro
CREATE TABLE IF NOT EXISTS llantas_carro (
                                             id INTEGER PRIMARY KEY AUTOINCREMENT,
                                             producto_id INTEGER,
                                             codigo VARCHAR NOT NULL DEFAULT '',
                                             marca VARCHAR,
                                             tamano VARCHAR,
                                             capacidad_maxima VARCHAR,
                                             psi INTEGER,
                                             precio REAL NOT NULL DEFAULT 0,
                                             stock INTEGER NOT NULL DEFAULT 1,
                                             imagen VARCHAR NOT NULL DEFAULT '',
                                             FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 6. Llantas para bicicleta
CREATE TABLE IF NOT EXISTS llantas_bicicleta (
                                                 id INTEGER PRIMARY KEY AUTOINCREMENT,
                                                 producto_id INTEGER,
                                                 codigo VARCHAR NOT NULL DEFAULT '',
                                                 marca VARCHAR,
                                                 tipo VARCHAR CHECK (tipo IN ('Circular', 'Cuadrado')),
                                                 medida VARCHAR,
                                                 precio REAL NOT NULL DEFAULT 0,
                                                 stock INTEGER NOT NULL DEFAULT 1,
                                                 imagen VARCHAR NOT NULL DEFAULT '',
                                                 FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 7. Cámaras para carro
CREATE TABLE IF NOT EXISTS camaras_carro (
                                             id INTEGER PRIMARY KEY AUTOINCREMENT,
                                             producto_id INTEGER,
                                             codigo VARCHAR NOT NULL DEFAULT '',
                                             marca VARCHAR,
                                             rin VARCHAR,
                                             precio REAL NOT NULL DEFAULT 0,
                                             stock INTEGER NOT NULL DEFAULT 1,
                                             imagen VARCHAR NOT NULL DEFAULT '',
                                             FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 8. Aceites para motocicleta
CREATE TABLE IF NOT EXISTS aceites_motocicleta (
                                                   id INTEGER PRIMARY KEY AUTOINCREMENT,
                                                   producto_id INTEGER,
                                                   codigo VARCHAR NOT NULL DEFAULT '',
                                                   marca VARCHAR,
                                                   contenido_ml INTEGER NOT NULL DEFAULT 0,
                                                   tiempos INTEGER NOT NULL DEFAULT 4,
                                                   precio REAL NOT NULL DEFAULT 0,
                                                   stock INTEGER NOT NULL DEFAULT 1,
                                                   imagen VARCHAR NOT NULL DEFAULT '',
                                                   FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 9. Líquido para frenos
CREATE TABLE IF NOT EXISTS liquidos_frenos (
                                               id INTEGER PRIMARY KEY AUTOINCREMENT,
                                               producto_id INTEGER,
                                               codigo VARCHAR NOT NULL DEFAULT '',
                                               marca VARCHAR,
                                               contenido_ml INTEGER NOT NULL DEFAULT 0,
                                               precio REAL NOT NULL DEFAULT 0,
                                               stock INTEGER NOT NULL DEFAULT 1,
                                               imagen VARCHAR NOT NULL DEFAULT '',
                                               FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 10. Lubricante multipropósito
CREATE TABLE IF NOT EXISTS lubricantes_multiproposito (
                                                          id INTEGER PRIMARY KEY AUTOINCREMENT,
                                                          producto_id INTEGER,
                                                          codigo VARCHAR NOT NULL DEFAULT '',
                                                          nombre VARCHAR,
                                                          contenido_ml INTEGER NOT NULL DEFAULT 0,
                                                          precio REAL NOT NULL DEFAULT 0,
                                                          stock INTEGER NOT NULL DEFAULT 1,
                                                          imagen VARCHAR NOT NULL DEFAULT '',
                                                          FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 11. Balatas
CREATE TABLE IF NOT EXISTS balatas (
                                       id INTEGER PRIMARY KEY AUTOINCREMENT,
                                       producto_id INTEGER,
                                       codigo VARCHAR NOT NULL DEFAULT '',
                                       marca VARCHAR,
                                       numero VARCHAR,
                                       modelo VARCHAR NOT NULL DEFAULT '',
                                       tipo VARCHAR CHECK (tipo IN ('Liso', 'Cruzado', 'Codo')),
                                       precio REAL NOT NULL DEFAULT 0,
                                       stock INTEGER NOT NULL DEFAULT 1,
                                       imagen VARCHAR NOT NULL DEFAULT '',
                                       FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 12. Cadenas
CREATE TABLE IF NOT EXISTS cadenas (
                                       id INTEGER PRIMARY KEY AUTOINCREMENT,
                                       producto_id INTEGER,
                                       codigo VARCHAR NOT NULL DEFAULT '',
                                       marca VARCHAR,
                                       numero VARCHAR,
                                       dientes VARCHAR,
                                       precio REAL NOT NULL DEFAULT 0,
                                       stock INTEGER NOT NULL DEFAULT 1,
                                       imagen VARCHAR NOT NULL DEFAULT '',
                                       FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 13. Bujías
CREATE TABLE IF NOT EXISTS bujias (
                                      id INTEGER PRIMARY KEY AUTOINCREMENT,
                                      producto_id INTEGER,
                                      codigo VARCHAR NOT NULL DEFAULT '',
                                      marca VARCHAR,
                                      numero VARCHAR,
                                      precio REAL NOT NULL DEFAULT 0,
                                      stock INTEGER NOT NULL DEFAULT 1,
                                      imagen VARCHAR NOT NULL DEFAULT '',
                                      FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 14. Baleros
CREATE TABLE IF NOT EXISTS baleros (
                                       id INTEGER PRIMARY KEY AUTOINCREMENT,
                                       producto_id INTEGER,
                                       codigo VARCHAR NOT NULL DEFAULT '',
                                       marca VARCHAR,
                                       numero INTEGER NOT NULL DEFAULT 0,
                                       precio REAL NOT NULL DEFAULT 0,
                                       stock INTEGER NOT NULL DEFAULT 1,
                                       imagen VARCHAR NOT NULL DEFAULT '',
                                       FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE CASCADE
);

-- 15. Tabla de Usuarios (Admin y Vendedor)
CREATE TABLE IF NOT EXISTS Usuarios (
                                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                                        nombre_usuario VARCHAR NOT NULL UNIQUE, -- El UNIQUE evita que haya dos usuarios con el mismo nombre
                                        contrasena VARCHAR NOT NULL,
                                        rol VARCHAR NOT NULL CHECK (rol IN ('Admin', 'Vendedor')) -- Solo permite estos dos roles
);

-- 8. Tabla de Ventas (Cabecera)
CREATE TABLE IF NOT EXISTS ventas (
                                      id INTEGER PRIMARY KEY AUTOINCREMENT,
                                      folio VARCHAR NOT NULL,
                                      fecha VARCHAR NOT NULL,
                                      usuario_id INTEGER,
                                      metodo_pago VARCHAR NOT NULL DEFAULT 'Efectivo',
                                      subtotal REAL NOT NULL DEFAULT 0,
                                      descuento REAL NOT NULL DEFAULT 0,
                                      total REAL NOT NULL DEFAULT 0,
                                      monto_recibido REAL NOT NULL DEFAULT 0,
                                      cambio REAL NOT NULL DEFAULT 0,
                                      estado VARCHAR NOT NULL DEFAULT 'Completada',
                                      FOREIGN KEY (usuario_id) REFERENCES Usuarios(id) ON DELETE SET NULL
);

-- 9. Detalle de Ventas (Partidas)
CREATE TABLE IF NOT EXISTS detalle_ventas (
                                              id INTEGER PRIMARY KEY AUTOINCREMENT,
                                              venta_id INTEGER NOT NULL,
                                              producto_id INTEGER,
                                              tabla_origen VARCHAR NOT NULL,
                                              registro_id INTEGER NOT NULL,
                                              descripcion VARCHAR NOT NULL,
                                              cantidad INTEGER NOT NULL,
                                              precio_unitario REAL NOT NULL,
                                              subtotal REAL NOT NULL,
                                              FOREIGN KEY (venta_id) REFERENCES ventas(id) ON DELETE CASCADE,
                                              FOREIGN KEY (producto_id) REFERENCES productos(id) ON DELETE SET NULL
);
