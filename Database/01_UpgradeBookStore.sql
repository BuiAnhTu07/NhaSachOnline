-- Chạy thủ công trong đúng database đã có bốn bảng gốc. Dùng UTF-8.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;
    IF DB_NAME() IN ('master','tempdb','model','msdb')
        OR OBJECT_ID(N'dbo.Products','U') IS NULL
        OR OBJECT_ID(N'dbo.User','U') IS NULL
        OR OBJECT_ID(N'dbo.Orders','U') IS NULL
        OR OBJECT_ID(N'dbo.OrderLines','U') IS NULL
        THROW 50001, N'Không tìm thấy đủ bốn bảng gốc của nhà sách.', 1;

    IF OBJECT_ID(N'dbo.Categories','U') IS NULL
        CREATE TABLE dbo.Categories (
            Id int IDENTITY PRIMARY KEY,
            Name nvarchar(100) NOT NULL UNIQUE,
            Description nvarchar(500) NULL
        );
    IF OBJECT_ID(N'dbo.Authors','U') IS NULL
        CREATE TABLE dbo.Authors (
            Id int IDENTITY PRIMARY KEY,
            Name nvarchar(150) NOT NULL,
            Biography nvarchar(max) NULL
        );
    IF OBJECT_ID(N'dbo.OrderStatusHistory','U') IS NULL
    BEGIN
        CREATE TABLE dbo.OrderStatusHistory (
            Id int IDENTITY PRIMARY KEY,
            OrderId int NOT NULL REFERENCES dbo.Orders(Id),
            Status varchar(50) NOT NULL,
            ChangedAt datetime2 NOT NULL
        );
        CREATE INDEX IX_History_Order ON dbo.OrderStatusHistory(OrderId,Id);
        INSERT dbo.OrderStatusHistory(OrderId,Status,ChangedAt)
            SELECT Id,Status,SYSDATETIME() FROM dbo.Orders;
    END;
    IF COL_LENGTH('dbo.Products','CategoryId') IS NULL
        ALTER TABLE dbo.Products ADD CategoryId int NULL
            CONSTRAINT FK_Products_Categories REFERENCES dbo.Categories(Id);
    IF COL_LENGTH('dbo.Products','AuthorId') IS NULL
        ALTER TABLE dbo.Products ADD AuthorId int NULL
            CONSTRAINT FK_Products_Authors REFERENCES dbo.Authors(Id);
    IF COL_LENGTH('dbo.Products','Description') IS NULL
        ALTER TABLE dbo.Products ADD Description nvarchar(max) NULL;
    IF COL_LENGTH('dbo.Products','Publisher') IS NULL
        ALTER TABLE dbo.Products ADD Publisher nvarchar(200) NULL;
    IF COL_LENGTH('dbo.Products','PublishYear') IS NULL
        ALTER TABLE dbo.Products ADD PublishYear int NULL;
    IF COL_LENGTH('dbo.Products','PageCount') IS NULL
        ALTER TABLE dbo.Products ADD PageCount int NULL;
    IF COL_LENGTH('dbo.Products','ISBN') IS NULL
        ALTER TABLE dbo.Products ADD ISBN nvarchar(30) NULL;
    IF COL_LENGTH('dbo.Products','BookVersion') IS NULL
        ALTER TABLE dbo.Products ADD BookVersion rowversion;
    IF COL_LENGTH('dbo.User','IsPasswordHashed') IS NULL
        ALTER TABLE dbo.[User] ADD IsPasswordHashed bit NOT NULL
            CONSTRAINT DF_User_Hashed DEFAULT(0);
    IF COL_LENGTH('dbo.User','SessionVersion') IS NULL
        ALTER TABLE dbo.[User] ADD SessionVersion uniqueidentifier NOT NULL
            CONSTRAINT DF_User_SessionVersion DEFAULT NEWID();
    IF COL_LENGTH('dbo.Orders','CheckoutKey') IS NULL
        ALTER TABLE dbo.Orders ADD CheckoutKey uniqueidentifier NULL;
    IF COL_LENGTH('dbo.OrderLines','BookName') IS NULL
        ALTER TABLE dbo.OrderLines ADD BookName nvarchar(200) NULL;

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Orders') AND name='UX_Orders_CheckoutKey')
        EXEC(N'CREATE UNIQUE INDEX UX_Orders_CheckoutKey ON dbo.Orders(CheckoutKey) WHERE CheckoutKey IS NOT NULL');
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Orders') AND name='IX_Orders_UserDate')
        CREATE INDEX IX_Orders_UserDate ON dbo.Orders(UserId,OrderDate DESC);
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Products') AND name='IX_Products_Category')
        EXEC(N'CREATE INDEX IX_Products_Category ON dbo.Products(CategoryId)');
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id=OBJECT_ID('dbo.Products') AND name='IX_Products_Author')
        EXEC(N'CREATE INDEX IX_Products_Author ON dbo.Products(AuthorId)');

    INSERT dbo.Categories(Name)
    SELECT v.Name FROM (VALUES
       (N'Văn học'),(N'Kinh tế'),(N'Kỹ năng sống'),(N'Thiếu nhi'),
       (N'Công nghệ thông tin'),(N'Ngoại ngữ'),(N'Tâm lý học'),
       (N'Lịch sử'),(N'Khoa học')
    ) v(Name)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Categories c WHERE c.Name=v.Name);
    COMMIT;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT>0 ROLLBACK;
    THROW;
END CATCH;

