-- SmartPOS System
-- SQLite Database Setup
-- Retail Billing and Inventory Management System

-- 1. Products Table
CREATE TABLE IF NOT EXISTS Products (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    ProductName TEXT NOT NULL,
    ProductID TEXT NOT NULL UNIQUE,
    Category TEXT,
    Quantity INTEGER,
    Price REAL
);

-- 2. Sales Table
CREATE TABLE IF NOT EXISTS Sales (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    CustomerName TEXT,
    ProductName TEXT,
    Quantity INTEGER,
    TotalAmount REAL,
    SaleDate TEXT
);

-- 3. Users Table
CREATE TABLE IF NOT EXISTS Users (
    Id INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,
    Password TEXT NOT NULL,
    Role TEXT NOT NULL,
    IsDeleted INTEGER NOT NULL DEFAULT 0
);

-- Demo Users
INSERT OR IGNORE INTO Users (Username, Password, Role, IsDeleted)
VALUES
    ('StoreAdmin', 'Store123', 'Admin', 0),
    ('StoreUser', 'User123', 'User', 0);