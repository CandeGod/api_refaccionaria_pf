Create Database RefaccionariaPF;

go

use RefaccionariaPF;

USE master;
GO

IF DB_ID(N'RefaccionariaPF') IS NULL
    EXEC(N'CREATE DATABASE RefaccionariaPF');
GO

USE RefaccionariaPF;

BEGIN TRANSACTION;

-- 1. TABLAS

CREATE TABLE dbo.Categoria (
    IdCategoria INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(80) NOT NULL UNIQUE
);

CREATE TABLE dbo.Refaccion (
    IdRefaccion INT IDENTITY(1,1) PRIMARY KEY,
    IdCategoria INT NOT NULL,
    Codigo VARCHAR(30) NOT NULL UNIQUE,
    Nombre NVARCHAR(120) NOT NULL,
    Marca NVARCHAR(80) NOT NULL,
    Descripcion NVARCHAR(200) NULL,
    Precio DECIMAL(12,2) NOT NULL CHECK (Precio >= 0),
    Existencias INT NOT NULL DEFAULT 0 CHECK (Existencias >= 0),

    FOREIGN KEY (IdCategoria) REFERENCES dbo.Categoria(IdCategoria)
);

CREATE TABLE dbo.Pedido (
    IdPedido INT IDENTITY(1,1) PRIMARY KEY,
    NombreCliente NVARCHAR(120) NOT NULL,
    FechaRegistro DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    Estado VARCHAR(15) NOT NULL DEFAULT 'PENDIENTE'
        CHECK (Estado IN (
            'PENDIENTE', 'RECOLECCION', 'VERIFICACION', 'EMPAQUETADO',
            'LISTO', 'EN_CAMINO', 'ENTREGADO', 'CANCELADO'
        )),
    MetodoEntrega VARCHAR(10) NULL
        CHECK (MetodoEntrega IN ('SUCURSAL', 'DOMICILIO')),
    Domicilio NVARCHAR(250) NULL,
    Latitud DECIMAL(9,6) NULL CHECK (Latitud BETWEEN -90 AND 90),
    Longitud DECIMAL(9,6) NULL CHECK (Longitud BETWEEN -180 AND 180),
    DistanciaKm DECIMAL(9,3) NULL CHECK (DistanciaKm >= 0),
    FechaCierre DATETIME2(0) NULL,

    -- Un envío a domicilio necesita una dirección y una ruta calculada.
    CHECK (MetodoEntrega <> 'DOMICILIO' OR (
        Domicilio IS NOT NULL AND Latitud IS NOT NULL
        AND Longitud IS NOT NULL AND DistanciaKm IS NOT NULL
    ))
);

CREATE TABLE dbo.DetallePedido (
    IdDetallePedido INT IDENTITY(1,1) PRIMARY KEY,
    IdPedido INT NOT NULL,
    IdRefaccion INT NOT NULL,
    Cantidad INT NOT NULL CHECK (Cantidad > 0),
    PrecioUnitario DECIMAL(12,2) NOT NULL CHECK (PrecioUnitario >= 0),

    FOREIGN KEY (IdPedido) REFERENCES dbo.Pedido(IdPedido),
    FOREIGN KEY (IdRefaccion) REFERENCES dbo.Refaccion(IdRefaccion),
    UNIQUE (IdPedido, IdRefaccion)
);

CREATE INDEX IX_Refaccion_IdCategoria ON dbo.Refaccion(IdCategoria);

-- 2. DATOS DE PRUEBA

INSERT INTO dbo.Categoria (Nombre)
VALUES (N'Filtros'), (N'Frenos'), (N'Sistema eléctrico');

DECLARE @Filtros INT = (SELECT IdCategoria FROM dbo.Categoria WHERE Nombre = N'Filtros');
DECLARE @Frenos INT = (SELECT IdCategoria FROM dbo.Categoria WHERE Nombre = N'Frenos');
DECLARE @Electrico INT = (SELECT IdCategoria FROM dbo.Categoria WHERE Nombre = N'Sistema eléctrico');

-- Las existencias son las unidades disponibles después de los pedidos de ejemplo.
INSERT INTO dbo.Refaccion (IdCategoria, Codigo, Nombre, Marca, Precio, Existencias)
VALUES
    (@Filtros,   'FIL-001', N'Filtro de aceite', N'Gonher', 125.50, 18),
    (@Filtros,   'FIL-002', N'Filtro de aire',   N'FRAM',   210.00, 12),
    (@Frenos,    'FRE-001', N'Juego de balatas', N'Brembo', 780.00,  5),
    (@Electrico, 'ELE-001', N'Bujía de cobre',   N'NGK',     85.00, 20);

-- Ambos pedidos comienzan en PENDIENTE para probar dos simulaciones.
INSERT INTO dbo.Pedido (NombreCliente) VALUES (N'Ana Torres');
DECLARE @Ana INT = CONVERT(INT, SCOPE_IDENTITY());

INSERT INTO dbo.Pedido (NombreCliente) VALUES (N'Luis Méndez');
DECLARE @Luis INT = CONVERT(INT, SCOPE_IDENTITY());

-- Ana pidió dos filtros y cuatro bujías. Luis pidió un juego de balatas.
-- Cada renglón copia el precio vigente al registrar la venta.
INSERT INTO dbo.DetallePedido (IdPedido, IdRefaccion, Cantidad, PrecioUnitario)
SELECT @Ana, IdRefaccion, 2, Precio FROM dbo.Refaccion WHERE Codigo = 'FIL-001';

INSERT INTO dbo.DetallePedido (IdPedido, IdRefaccion, Cantidad, PrecioUnitario)
SELECT @Ana, IdRefaccion, 4, Precio FROM dbo.Refaccion WHERE Codigo = 'ELE-001';

INSERT INTO dbo.DetallePedido (IdPedido, IdRefaccion, Cantidad, PrecioUnitario)
SELECT @Luis, IdRefaccion, 1, Precio FROM dbo.Refaccion WHERE Codigo = 'FRE-001';

-- Ejemplo de un cambio de precio posterior a la venta.
UPDATE dbo.Refaccion SET Precio = 135.00 WHERE Codigo = 'FIL-001';

COMMIT TRANSACTION;

-- 3. PRIMER JOIN: catálogo de refacciones con su categoría

SELECT r.Codigo, r.Nombre, r.Marca, c.Nombre AS Categoria,
       r.Precio, r.Existencias
FROM dbo.Refaccion AS r
JOIN dbo.Categoria AS c ON c.IdCategoria = r.IdCategoria
ORDER BY r.Codigo;

-- 4. SEGUNDO JOIN: detalle de un pedido con sus refacciones

DECLARE @IdPedido INT = 1; -- Usa 1 para Ana o 2 para Luis.

SELECT p.IdPedido, p.NombreCliente, p.Estado, r.Nombre AS Refaccion,
       d.Cantidad, d.PrecioUnitario,
       d.Cantidad * d.PrecioUnitario AS Subtotal
FROM dbo.Pedido AS p
JOIN dbo.DetallePedido AS d ON d.IdPedido = p.IdPedido
JOIN dbo.Refaccion AS r ON r.IdRefaccion = d.IdRefaccion
WHERE p.IdPedido = @IdPedido
ORDER BY r.Codigo;