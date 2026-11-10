-- 1. Tabla de Categorías
CREATE TABLE IF NOT EXISTS categorias (
                                          id INTEGER PRIMARY KEY AUTOINCREMENT,
                                          nombre VARCHAR(100) NOT NULL,
    descripcion TEXT
    );

-- 2. Tabla de Proveedores
CREATE TABLE IF NOT EXISTS proveedores (
                                           id INTEGER PRIMARY KEY AUTOINCREMENT,
                                           nombre VARCHAR(100) NOT NULL,
    telefono VARCHAR(20),
    email VARCHAR(100),
    direccion TEXT
    );

-- 3. Tabla de Productos (Relacionada con Categorías y Proveedores)
CREATE TABLE IF NOT EXISTS productos (
                                         id INTEGER PRIMARY KEY AUTOINCREMENT,
                                         nombre VARCHAR(150) NOT NULL,
    descripcion TEXT,
    precio DECIMAL(10, 2) NOT NULL CHECK (precio >= 0),
    stock INT NOT NULL DEFAULT 0 CHECK (stock >= 0),
    categoria_id INT,
    proveedor_id INT,
    fecha_creacion DATETIME DEFAULT CURRENT_TIMESTAMP,

    -- Claves foráneas (Relaciones)
    CONSTRAINT fk_productos_categorias
    FOREIGN KEY (categoria_id) REFERENCES categorias(id)
    ON DELETE SET NULL
    ON UPDATE CASCADE,

    CONSTRAINT fk_productos_proveedores
    FOREIGN KEY (proveedor_id) REFERENCES proveedores(id)
    ON DELETE SET NULL
    ON UPDATE CASCADE
    );