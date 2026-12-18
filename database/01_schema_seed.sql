-- ArenaMatch? No: esquema académico de ComisionesVentas_MVC.
-- Ejecutar sobre una base creada por el estudiante. No contiene DROP DATABASE.
IF OBJECT_ID('dbo.Vendedor','U') IS NULL
BEGIN
    CREATE TABLE dbo.Vendedor (
        IdVendedor INT IDENTITY(1,1) CONSTRAINT PK_Vendedor PRIMARY KEY,
        NombreCompleto NVARCHAR(120) NOT NULL,
        Correo NVARCHAR(254) NOT NULL CONSTRAINT UQ_Vendedor_Correo UNIQUE,
        Activo BIT NOT NULL CONSTRAINT DF_Vendedor_Activo DEFAULT 1
    );
END;
IF OBJECT_ID('dbo.Reglas','U') IS NULL
BEGIN
    CREATE TABLE dbo.Reglas (
        IdRegla INT IDENTITY(1,1) CONSTRAINT PK_Reglas PRIMARY KEY,
        Nombre NVARCHAR(80) NOT NULL,
        MontoMinimo DECIMAL(18,2) NOT NULL CONSTRAINT CK_Reglas_Min CHECK (MontoMinimo >= 0),
        MontoMaximo DECIMAL(18,2) NOT NULL CONSTRAINT CK_Reglas_Max CHECK (MontoMaximo >= MontoMinimo),
        PorcentajeComision DECIMAL(5,2) NOT NULL CONSTRAINT CK_Reglas_Porcentaje CHECK (PorcentajeComision >= 0 AND PorcentajeComision <= 100),
        Activa BIT NOT NULL CONSTRAINT DF_Reglas_Activa DEFAULT 1
    );
END;
IF OBJECT_ID('dbo.Ventas','U') IS NULL
BEGIN
    CREATE TABLE dbo.Ventas (
        IdVenta INT IDENTITY(1,1) CONSTRAINT PK_Ventas PRIMARY KEY,
        IdVendedor INT NOT NULL CONSTRAINT FK_Ventas_Vendedor REFERENCES dbo.Vendedor(IdVendedor),
        FechaVenta DATE NOT NULL,
        MontoVenta DECIMAL(18,2) NOT NULL CONSTRAINT CK_Ventas_Monto CHECK (MontoVenta > 0),
        Producto NVARCHAR(120) NOT NULL,
        Estado NVARCHAR(20) NOT NULL CONSTRAINT DF_Ventas_Estado DEFAULT N'Confirmada'
    );
END;
IF NOT EXISTS (SELECT 1 FROM dbo.Vendedor)
BEGIN
    INSERT dbo.Vendedor (NombreCompleto,Correo) VALUES (N'Ana López',N'ana@empresa.test'),(N'Bruno Torres',N'bruno@empresa.test'),(N'Carla Méndez',N'carla@empresa.test');
    INSERT dbo.Reglas (Nombre,MontoMinimo,MontoMaximo,PorcentajeComision) VALUES (N'Ventas estándar',0,999.99,3),(N'Ventas preferentes',1000,4999.99,5),(N'Ventas premium',5000,999999999,8);
    INSERT dbo.Ventas (IdVendedor,FechaVenta,MontoVenta,Producto) VALUES (1,'2026-12-01',800,N'Plan Básico'),(1,'2026-12-04',1250,N'Plan Profesional'),(2,'2026-12-07',5800,N'Plan Corporativo'),(2,'2026-12-10',420,N'Soporte adicional'),(3,'2026-12-12',2300,N'Plan Profesional'),(3,'2026-12-15',6700,N'Plan Corporativo');
END;
CREATE INDEX IX_Ventas_FechaVenta ON dbo.Ventas(FechaVenta);
CREATE INDEX IX_Ventas_VendedorFecha ON dbo.Ventas(IdVendedor,FechaVenta);
