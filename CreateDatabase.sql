-- Script to create AssesmentDb database in SQL Server Management Studio
-- Run this script in SSMS before running the application

-- Create database if it doesn't exist
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'AssesmentDb')
BEGIN
    CREATE DATABASE AssesmentDb;
    PRINT 'Database AssesmentDb created successfully.';
END
ELSE
BEGIN
    PRINT 'Database AssesmentDb already exists.';
END
GO

USE AssesmentDb;
GO

PRINT 'Database is ready. Now run the Entity Framework migrations from your application.';
PRINT 'Execute: dotnet ef database update';
GO