-- MathEasy, Exercice 3 : requêtes et procédures stockées (SQL Server).
-- Exécution : sqlcmd -S .\SQLEXPRESS01 -E -C -f 65001 -i Database\scripts-exercice3.sql
-- Les tables sont créées par les migrations EF Core (dotnet ef database update).

-- Création de la base MathEasyDB
IF DB_ID(N'MathEasyDB') IS NULL
    CREATE DATABASE MathEasyDB;
GO

-- Liste des tables de la base
USE MathEasyDB;
GO
SELECT TABLE_SCHEMA, TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;
GO

-- Procédures stockées (identiques à la migration ProceduresStockees)
CREATE OR ALTER PROCEDURE dbo.RechercherUneTable
    @NomTable sysname
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TABLE_SCHEMA, TABLE_NAME
    FROM INFORMATION_SCHEMA.TABLES
    WHERE TABLE_TYPE = 'BASE TABLE'
      AND TABLE_NAME = @NomTable
    ORDER BY TABLE_SCHEMA;
END
GO

CREATE OR ALTER PROCEDURE dbo.ProgressionEtudiant
    @StudentId int
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.Id AS ChapterId,
           c.Title AS ChapterTitle,
           COUNT(*) AS AttemptCount,
           CAST(AVG(a.Score) AS decimal(6, 2)) AS AverageScore,
           MAX(a.Score) AS BestScore,
           CAST((SELECT COALESCE(SUM(e.Points), 0)
                 FROM dbo.Exercises AS e
                 WHERE e.ChapterId = c.Id) AS decimal(6, 2)) AS MaxScore
    FROM dbo.Attempts AS a
    INNER JOIN dbo.Chapters AS c ON c.Id = a.ChapterId
    WHERE a.StudentId = @StudentId
      AND a.CompletedAt IS NOT NULL
    GROUP BY c.Id, c.Title, c.DisplayOrder
    ORDER BY c.DisplayOrder;
END
GO

-- Vérifie que la procédure RechercherUneTable existe
SELECT * FROM sys.procedures WHERE name = 'RechercherUneTable';
GO

-- Exemples d'appel
EXEC dbo.RechercherUneTable @NomTable = N'Students';
GO
EXEC dbo.ProgressionEtudiant @StudentId = 1;
GO
