CREATE DATABASE PTGestionInventario;
GO

USE PTGestionInventario
GO

CREATE TABLE Productos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Codigo NVARCHAR(50) NOT NULL,
    Nombre NVARCHAR(150) NOT NULL,
    Descripcion NVARCHAR(500) NULL,
    Precio DECIMAL(18,2) NOT NULL,
    Cantidad INT NOT NULL,
    Bitacora NVARCHAR(MAX) NULL,
    Activo BIT NOT NULL DEFAULT(1)
);
GO

CREATE PROCEDURE sp_GetProductos
    AS
    BEGIN
        SET NOCOUNT ON;

        SELECT *
        FROM Productos;
    END;
GO

CREATE TABLE Pedidos (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CodigoPedido NVARCHAR(50) NOT NULL,
    FechaPedido DATETIME2 NOT NULL DEFAULT(GETDATE()),
    Estado NVARCHAR(20) NOT NULL,  -- Ej: 'Pendiente', 'Completado', 'Cancelado', 'Rechazado'
    Total DECIMAL(18,2) NOT NULL DEFAULT(0)
);
GO

CREATE TABLE PedidoDetalle (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PedidoId INT NOT NULL,
    ProductoId INT NOT NULL,
    Cantidad INT NOT NULL,
    PrecioUnitario DECIMAL(18,2) NOT NULL,
    Subtotal AS (Cantidad * PrecioUnitario) PERSISTED,
    CONSTRAINT FK_PedidoDetalle_Pedido FOREIGN KEY (PedidoId) REFERENCES Pedidos(Id),
    CONSTRAINT FK_PedidoDetalle_Producto FOREIGN KEY (ProductoId) REFERENCES Productos(Id)
);
GO