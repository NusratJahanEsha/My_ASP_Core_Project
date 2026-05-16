USE R67_MagicShop
GO


CREATE PROC spInsertChocolate
    @name NVARCHAR(100),
    @firstIntroducedOn DATE,
    @price MONEY,
    @onSale BIT,
    @picture NVARCHAR(200),
    @brandId INT,
    @chocolateTypeId INT,
    @supplierId INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Chocolates
        (Name, FirstIntroducedOn, Price, OnSale, Picture,
         BrandId, ChocolateTypeId, SupplierId)
    VALUES
        (@name, @firstIntroducedOn, @price, @onSale, @picture,
         @brandId, @chocolateTypeId, @supplierId)

    SELECT SCOPE_IDENTITY() AS NewChocolateId
END
GO

CREATE PROC spInsertStock
    @chocolateId INT,
    @quantity INT,
    @stockDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Stocks
        (ChocolateId, Quantity, StockDate)
    VALUES
        (@chocolateId, @quantity, @stockDate)

    SELECT SCOPE_IDENTITY() AS NewStockId
END
GO


CREATE PROC spGetChocolates
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        c.ChocolateId,
        c.Name,
        c.FirstIntroducedOn,
        c.Price,
        c.OnSale,
        c.Picture,
        b.BrandName,
        t.TypeName,
        s.SupplierName
    FROM Chocolates c
    INNER JOIN Brands b ON c.BrandId = b.BrandId
    INNER JOIN ChocolateTypes t ON c.ChocolateTypeId = t.ChocolateTypeId
    INNER JOIN Suppliers s ON c.SupplierId = s.SupplierId
END
GO

CREATE PROC spGetChocolateDetails
    @chocolateId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT * FROM Chocolates
    WHERE ChocolateId = @chocolateId

    SELECT * FROM Stocks
    WHERE ChocolateId = @chocolateId
END
GO

CREATE PROC spUpdateChocolate
    @chocolateId INT,
    @name NVARCHAR(100),
    @firstIntroducedOn DATE,
    @price MONEY,
    @onSale BIT,
    @picture NVARCHAR(200),
    @brandId INT,
    @chocolateTypeId INT,
    @supplierId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Chocolates
    SET Name = @name,
        FirstIntroducedOn = @firstIntroducedOn,
        Price = @price,
        OnSale = @onSale,
        Picture = @picture,
        BrandId = @brandId,
        ChocolateTypeId = @chocolateTypeId,
        SupplierId = @supplierId
    WHERE ChocolateId = @chocolateId
END
GO

CREATE PROC spDeleteChocolate
    @chocolateId INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Stocks
    WHERE ChocolateId = @chocolateId

    DELETE FROM Chocolates
    WHERE ChocolateId = @chocolateId
END
GO
