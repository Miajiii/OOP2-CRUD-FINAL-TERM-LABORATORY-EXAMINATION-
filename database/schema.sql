-- ===================================================================
-- Database Schema for Inventory Management System
-- File: schema.sql
-- Database: InventoryManagementDB
-- Target Engine: Microsoft SQL Server (2014, 2016, 2019, 2022, Express)
-- ===================================================================

-- 1. Create Database if not exists
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'InventoryManagementDB')
BEGIN
    CREATE DATABASE InventoryManagementDB;
END
GO

USE InventoryManagementDB;
GO

-- 2. Create Users Table for Authentication (Sign-Up & Sign-In)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        UserID       INT PRIMARY KEY IDENTITY(1,1),
        FullName     NVARCHAR(100) NOT NULL,
        Username     NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(256) NOT NULL,
        Role         NVARCHAR(30) NOT NULL DEFAULT 'Staff',
        CreatedAt    DATETIME DEFAULT GETDATE()
    );
END
GO

-- 3. Create Products Table with proper constraints
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Products')
BEGIN
    CREATE TABLE Products (
        ProductID   INT PRIMARY KEY IDENTITY(1,1),
        ProductName NVARCHAR(100) NOT NULL,
        Category    NVARCHAR(50) NOT NULL,
        Quantity    INT NOT NULL DEFAULT 0,
        UnitPrice   DECIMAL(18,2) NOT NULL DEFAULT 0.00,
        Supplier    NVARCHAR(100),
        Status      NVARCHAR(20) NOT NULL DEFAULT 'In Stock',
        CreatedAt   DATETIME DEFAULT GETDATE(),
        CONSTRAINT CHK_Quantity CHECK (Quantity >= 0),
        CONSTRAINT CHK_UnitPrice CHECK (UnitPrice >= 0.00)
    );
END
GO

-- 3. Insert Initial Sample / Seed Records
IF NOT EXISTS (SELECT * FROM Products)
BEGIN
    INSERT INTO Products (ProductName, Category, Quantity, UnitPrice, Supplier, Status)
    VALUES 
        (N'Wireless Mouse',      'Electronics',  45,  1200.00, 'Logitech BD',      'In Stock'),
        (N'Mechanical Keyboard', 'Electronics',  20,  3800.00, 'Redragon Store',   'In Stock'),
        (N'Office Desk Chair',   'Furniture',     8, 11500.00, 'Hatil Furniture',  'In Stock'),
        (N'A4 Paper (500 pcs)',  'Stationery',  120,   450.00, 'Bashundhara Paper','In Stock'),
        (N'Gel Pen (Box of 10)', 'Stationery',  200,   150.00, 'Matador Group',    'In Stock'),
        (N'USB-C Hub Multiport', 'Electronics',   0,  2800.00, 'UGREEN Official',  'Out of Stock');
END
GO

-- Verification Check
SELECT 
    ProductID, 
    ProductName, 
    Category, 
    Quantity, 
    UnitPrice, 
    (Quantity * UnitPrice) AS TotalValue, 
    Supplier, 
    Status 
FROM Products;
GO
