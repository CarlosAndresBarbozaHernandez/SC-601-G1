-- =============================================================
-- 00_Borrar_Todo.sql
-- Deja SQL Server limpio para empezar de cero:
--   1) Borra la base ProductDB si existe.
--   2) Borra las tablas de ProductDB que se hayan creado por error en master
--      (pasa cuando el script principal falla al inicio).
-- No toca ninguna otra base de datos.
-- =============================================================
USE [master]
GO

IF DB_ID('ProductDB') IS NOT NULL
BEGIN
    ALTER DATABASE [ProductDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [ProductDB];
    PRINT 'ProductDB borrada.';
END
ELSE
    PRINT 'ProductDB no existía.';
GO

USE [master]
GO
DROP TABLE IF EXISTS dbo.Products, dbo.AspNetUserRoles, dbo.AspNetUserClaims,
    dbo.AspNetUserLogins, dbo.AspNetUsers, dbo.AspNetRoles, dbo.Categories,
    dbo.Components, dbo.Inventory, dbo.Notifications, dbo.Roles, dbo.Suppliers,
    dbo.Tasks, dbo.UserActions, dbo.UserRoles, dbo.Users, dbo.[__MigrationHistory];
PRINT 'master revisada: listo para correr 01_productdb.sql';
GO
