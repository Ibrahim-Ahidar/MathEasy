using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MathEasy_EtudeDesFonctions.Data.Migrations
{
    /// <inheritdoc />
    public partial class ProceduresStockees : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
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
                """);

            migrationBuilder.Sql(
                """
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
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.ProgressionEtudiant;");
            migrationBuilder.Sql("DROP PROCEDURE IF EXISTS dbo.RechercherUneTable;");
        }
    }
}
