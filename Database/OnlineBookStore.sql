IF DB_ID('OnlineBookStoreDb') IS NULL
BEGIN
    CREATE DATABASE OnlineBookStoreDb;
END
GO

USE OnlineBookStoreDb;
GO

IF OBJECT_ID('dbo.OrderItems', 'U') IS NOT NULL DROP TABLE dbo.OrderItems;
IF OBJECT_ID('dbo.CartItems', 'U') IS NOT NULL DROP TABLE dbo.CartItems;
IF OBJECT_ID('dbo.Orders', 'U') IS NOT NULL DROP TABLE dbo.Orders;
IF OBJECT_ID('dbo.Carts', 'U') IS NOT NULL DROP TABLE dbo.Carts;
IF OBJECT_ID('dbo.Books', 'U') IS NOT NULL DROP TABLE dbo.Books;
IF OBJECT_ID('dbo.Categories', 'U') IS NOT NULL DROP TABLE dbo.Categories;
GO

CREATE TABLE dbo.Categories (
    CategoryId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
    Name NVARCHAR(80) NOT NULL,
    Description NVARCHAR(250) NULL
);

CREATE TABLE dbo.Books (
    BookId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Books PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Author NVARCHAR(150) NOT NULL,
    ISBN NVARCHAR(20) NOT NULL,
    CategoryId INT NOT NULL,
    Description NVARCHAR(1500) NOT NULL,
    Price DECIMAL(18,2) NOT NULL,
    StockQuantity INT NOT NULL,
    CoverImageUrl NVARCHAR(600) NULL,
    PublishedDate DATETIME2 NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Books_CreatedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Books_ISBN UNIQUE (ISBN),
    CONSTRAINT FK_Books_Categories FOREIGN KEY (CategoryId) REFERENCES dbo.Categories(CategoryId)
);

CREATE TABLE dbo.Carts (
    CartId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Carts PRIMARY KEY,
    CustomerId NVARCHAR(450) NOT NULL,
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Carts_CreatedAt DEFAULT SYSUTCDATETIME()
);

CREATE TABLE dbo.CartItems (
    CartItemId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CartItems PRIMARY KEY,
    CartId INT NOT NULL,
    BookId INT NOT NULL,
    Quantity INT NOT NULL,
    CONSTRAINT FK_CartItems_Carts FOREIGN KEY (CartId) REFERENCES dbo.Carts(CartId) ON DELETE CASCADE,
    CONSTRAINT FK_CartItems_Books FOREIGN KEY (BookId) REFERENCES dbo.Books(BookId),
    CONSTRAINT UQ_CartItems_Cart_Book UNIQUE (CartId, BookId)
);

CREATE TABLE dbo.Orders (
    OrderId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
    CustomerId NVARCHAR(450) NOT NULL,
    OrderDate DATETIME2 NOT NULL CONSTRAINT DF_Orders_OrderDate DEFAULT SYSUTCDATETIME(),
    TotalAmount DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(20) NOT NULL
);

CREATE TABLE dbo.OrderItems (
    OrderItemId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_OrderItems PRIMARY KEY,
    OrderId INT NOT NULL,
    BookId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders(OrderId) ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Books FOREIGN KEY (BookId) REFERENCES dbo.Books(BookId)
);
GO

SET IDENTITY_INSERT dbo.Categories ON;
INSERT INTO dbo.Categories (CategoryId, Name, Description) VALUES
(1, 'Programming', 'Programming languages and software craft'),
(2, 'Database', 'Database systems and data management'),
(3, 'AI', 'Artificial intelligence and machine learning'),
(4, 'Networking', 'Computer networking and security'),
(5, 'Software Engineering', 'Architecture, testing, and project delivery');
SET IDENTITY_INSERT dbo.Categories OFF;

INSERT INTO dbo.Books (Title, Author, ISBN, CategoryId, Description, Price, StockQuantity, CoverImageUrl, PublishedDate) VALUES
('C# 12 in Depth', 'Nadia Khan', '9780000001001', 1, 'A practical guide to modern C# language features, LINQ, async programming, and clean application design.', 49.99, 25, '/images/book-programming-1.svg', '2024-02-12'),
('ASP.NET Core MVC Workshop', 'Bilal Ahmed', '9780000001002', 1, 'Build maintainable MVC applications with routing, validation, Identity, EF Core, and Bootstrap-based user interfaces.', 54.50, 18, '/images/book-programming-2.svg', '2024-05-08'),
('SQL Server for Developers', 'Sarah Malik', '9780000001003', 2, 'Covers relational design, indexes, stored procedures, transactions, and performance tuning for SQL Server.', 44.00, 30, '/images/book-database-1.svg', '2023-09-10'),
('Entity Framework Core Recipes', 'Hamza Noor', '9780000001004', 2, 'Hands-on recipes for Code First modeling, migrations, relationships, queries, and seeding with EF Core.', 39.75, 22, '/images/book-database-2.svg', '2024-01-20'),
('Machine Learning Foundations', 'Ayesha Qureshi', '9780000001005', 3, 'An accessible introduction to supervised learning, evaluation, feature engineering, and deployment concepts.', 59.99, 14, '/images/book-ai-1.svg', '2023-11-04'),
('Practical AI Systems', 'Omar Siddiqui', '9780000001006', 3, 'Design AI-enabled products using data pipelines, model monitoring, ethics, and resilient application integration.', 64.25, 12, '/images/book-ai-2.svg', '2024-03-15'),
('Computer Networks Illustrated', 'Mehwish Ali', '9780000001007', 4, 'A visual guide to TCP/IP, routing, DNS, HTTP, TLS, firewalls, and network troubleshooting.', 41.20, 28, '/images/book-networking-1.svg', '2022-08-02'),
('Network Security Essentials', 'Danish Raza', '9780000001008', 4, 'Learn practical defenses for authentication, encryption, secure transport, logging, and incident response.', 47.80, 19, '/images/book-networking-2.svg', '2023-06-18'),
('Clean Software Engineering', 'Zara Hussain', '9780000001009', 5, 'A field guide to requirements, agile planning, testing, maintainability, reviews, and technical documentation.', 52.00, 16, '/images/book-se-1.svg', '2024-04-05'),
('Design Patterns with .NET', 'Usman Tariq', '9780000001010', 5, 'Classic and modern design patterns explained with realistic .NET examples and tradeoffs.', 57.40, 20, '/images/book-se-2.svg', '2024-07-01');
GO

PRINT 'OnlineBookStoreDb custom store tables and catalog seed data created. Run EF Core migrations or start the app to create ASP.NET Identity tables and seed the admin account securely.';
