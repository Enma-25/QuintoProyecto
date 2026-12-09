-- Habilita trabajo con llaves foráneas
PRAGMA foreign_keys = ON; 

-- Tabla Producto
CREATE TABLE IF NOT EXISTS producto(
  id_producto INTEGER PRIMARY KEY,
  nombre TEXT NOT NULL,
  descripcion TEXT,
  fecha_vencimiento TEXT NOT NULL,
  precio REAL NOT NULL
);

-- Tabla Proveedor
CREATE TABLE IF NOT EXISTS proveedor(
  id_proveedor INTEGER PRIMARY KEY,
  nombre_empresa TEXT NOT NULL,
  telefono TEXT NOT NULL,
  ciudad TEXT NOT NULL
);

-- Tabla producto - proveedor
CREATE TABLE IF NOT EXISTS producto_proveedor(
  producto_id INTEGER NOT NULL,
  proveedor_id INTEGER NOT NULL,
  FOREIGN KEY(producto_id) REFERENCES producto(id_producto),
  FOREIGN KEY(proveedor_id) REFERENCES proveedor(id_proveedor),
  PRIMARY KEY(producto_id, proveedor_id)
);

-- Insertar productos
INSERT INTO producto(
  nombre, 
  descripcion,  
  fecha_vencimiento,
  precio
)
VALUES ('Loratadina 10mg', 'Antihistamínico 10 tabletas', '2029-01-20', 110.00);

INSERT INTO producto(
  nombre, 
  descripcion,  
  fecha_vencimiento,
  precio
)
VALUES ('Paracetamol 500mg', 'Analgésico caja de 20 tabletas', '2028-10-15', 150.00);

-- Insertar proveedores
INSERT INTO proveedor(
  nombre_empresa, 
  telefono,  
  ciudad
)
VALUES(
  'Distribuidora Farmacéutica del Este', 
  '809-555-0192', 
  'San Pedro de Macorís'
);

INSERT INTO proveedor(nombre_empresa, telefono, ciudad)
VALUES('Droguería Nacional del Caribe', '809-555-0245', 'Santiago');

INSERT INTO proveedor(nombre_empresa, telefono, ciudad)
VALUES('Laboratorios Alfa', '809-555-0140', 'Santo Domingo');

INSERT INTO proveedor(nombre_empresa, telefono, ciudad)
VALUES('FarmaSuministros RD', '829-555-0188', 'La Romana');

-- Insertar relaciones producto - proveedor
INSERT INTO producto_proveedor(producto_id, proveedor_id) VALUES (1, 1);
INSERT INTO producto_proveedor(producto_id, proveedor_id) VALUES (1, 3);
INSERT INTO producto_proveedor(producto_id, proveedor_id) VALUES (2, 2);

-- Consultar productos y proveedores con INNER JOIN
SELECT 
  producto.nombre, 
  descripcion, 
  nombre_empresa AS 'proveedor' 
FROM producto_proveedor
  INNER JOIN proveedor ON 
    producto_proveedor.proveedor_id = proveedor.id_proveedor
  INNER JOIN producto ON 
    producto_proveedor.producto_id = producto.id_producto;
