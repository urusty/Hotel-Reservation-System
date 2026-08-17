-- Manual setup script (optional). The app creates the database on first run via Database.Initialize().
-- Instance: (localdb)\MSSQLLocalDB
-- Database: HotelReservation

IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = N'HotelReservation')
    CREATE DATABASE [HotelReservation];
GO

USE [HotelReservation];
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Users')
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL UNIQUE,
    Password NVARCHAR(256) NOT NULL,
    Role NVARCHAR(50) NOT NULL
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Customers')
CREATE TABLE Customers (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(200) NOT NULL,
    Phone NVARCHAR(50) NULL,
    Email NVARCHAR(200) NULL,
    PaymentInfo NVARCHAR(100) NULL
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Rooms')
CREATE TABLE Rooms (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RoomNumber NVARCHAR(20) NOT NULL,
    RoomType NVARCHAR(50) NULL,
    PricePerNight DECIMAL(18,2) NOT NULL,
    Status NVARCHAR(50) NOT NULL,
    Floor INT NOT NULL,
    Beds INT NOT NULL DEFAULT 1,
    Description NVARCHAR(500) NULL,
    PhotoPath NVARCHAR(500) NULL
);
GO

IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Bookings')
CREATE TABLE Bookings (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId INT NOT NULL,
    RoomId INT NOT NULL,
    DateFrom DATE NOT NULL,
    DateTo DATE NOT NULL,
    CONSTRAINT FK_Bookings_Customers FOREIGN KEY (CustomerId) REFERENCES Customers(Id),
    CONSTRAINT FK_Bookings_Rooms FOREIGN KEY (RoomId) REFERENCES Rooms(Id)
);
GO
