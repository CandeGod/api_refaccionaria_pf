Create Database RefaccionariaPF;

go

use RefaccionariaPF;


-- TABLAS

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


--PRIMER JOIN: catálogo de refacciones con su categoría

SELECT r.Codigo, r.Nombre, r.Marca, c.Nombre AS Categoria,
       r.Precio, r.Existencias
FROM dbo.Refaccion AS r
JOIN dbo.Categoria AS c ON c.IdCategoria = r.IdCategoria
ORDER BY r.Codigo;

--SEGUNDO JOIN: detalle de un pedido con sus refacciones

DECLARE @IdPedido INT = 1; 

SELECT p.IdPedido, p.NombreCliente, p.Estado, r.Nombre AS Refaccion,
       d.Cantidad, d.PrecioUnitario,
       d.Cantidad * d.PrecioUnitario AS Subtotal
FROM dbo.Pedido AS p
JOIN dbo.DetallePedido AS d ON d.IdPedido = p.IdPedido
JOIN dbo.Refaccion AS r ON r.IdRefaccion = d.IdRefaccion
WHERE p.IdPedido = @IdPedido
ORDER BY r.Codigo;

select * from Refaccion