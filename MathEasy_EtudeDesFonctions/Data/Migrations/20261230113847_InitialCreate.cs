using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MathEasy_EtudeDesFonctions.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Chapters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chapters", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Exercises",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChapterId = table.Column<int>(type: "int", nullable: false),
                    Statement = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CorrectAnswer = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Explanation = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Points = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exercises", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Exercises_Chapters_ChapterId",
                        column: x => x.ChapterId,
                        principalTable: "Chapters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Attempts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    ChapterId = table.Column<int>(type: "int", nullable: false),
                    StartedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Score = table.Column<decimal>(type: "decimal(6,2)", precision: 6, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attempts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attempts_Chapters_ChapterId",
                        column: x => x.ChapterId,
                        principalTable: "Chapters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Attempts_Students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "Students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "StudentAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AttemptId = table.Column<int>(type: "int", nullable: false),
                    ExerciseId = table.Column<int>(type: "int", nullable: false),
                    Answer = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StudentAnswers_Attempts_AttemptId",
                        column: x => x.AttemptId,
                        principalTable: "Attempts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_StudentAnswers_Exercises_ExerciseId",
                        column: x => x.ExerciseId,
                        principalTable: "Exercises",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Chapters",
                columns: new[] { "Id", "Description", "DisplayOrder", "Title" },
                values: new object[,]
                {
                    { 1, "Domaine de définition, parité et calcul d'images.", 1, "Étude de fonctions" },
                    { 2, "Sommet, discriminant et sens d'ouverture de f(x) = ax² + bx + c.", 2, "Fonctions paraboliques" },
                    { 3, "Module, conjugué et opérations sur z = a + ib.", 3, "Nombres complexes" },
                    { 4, "Calcul de dérivées de fonctions polynômes.", 4, "Dérivées" }
                });

            migrationBuilder.InsertData(
                table: "Exercises",
                columns: new[] { "Id", "ChapterId", "CorrectAnswer", "Explanation", "Points", "Statement" },
                values: new object[,]
                {
                    { 1, 1, "11", "f(4) = 2 × 4 + 3 = 11.", 1m, "Soit f(x) = 2x + 3. Calculer f(4)." },
                    { 2, 1, "paire", "f(−x) = (−x)² = x² = f(x), donc f est paire.", 1m, "La fonction f(x) = x² est-elle paire ou impaire ? Répondre par un seul mot." },
                    { 3, 1, "2", "Le dénominateur x − 2 ne doit pas être nul, donc x ≠ 2.", 1m, "Quelle valeur de x est exclue du domaine de définition de f(x) = 1/(x − 2) ?" },
                    { 4, 1, "6", "f(−3) = (−3)² + (−3) = 9 − 3 = 6.", 1m, "Soit f(x) = x² + x. Calculer f(−3)." },
                    { 5, 2, "2", "α = −b / (2a) = 4 / 2 = 2.", 1m, "Soit f(x) = x² − 4x + 3. Donner l'abscisse du sommet." },
                    { 6, 2, "-1", "β = f(2) = 4 − 8 + 3 = −1.", 1m, "Soit f(x) = x² − 4x + 3. Donner l'ordonnée du sommet." },
                    { 7, 2, "1", "Δ = b² − 4ac = 25 − 24 = 1.", 1m, "Calculer le discriminant de x² − 5x + 6." },
                    { 8, 2, "bas", "Le coefficient a = −2 est négatif : la parabole est tournée vers le bas.", 1m, "La parabole y = −2x² + 1 est-elle tournée vers le haut ou vers le bas ? Répondre par haut ou bas." },
                    { 9, 3, "5", "|z| = √(3² + 4²) = √25 = 5.", 1m, "Calculer le module de z = 3 + 4i." },
                    { 10, 3, "2+5i", "Le conjugué de a + ib est a − ib, donc 2 + 5i.", 1m, "Donner le conjugué de z = 2 − 5i sous la forme a + bi." },
                    { 11, 3, "-1", "Par définition, i² = −1.", 1m, "Calculer i²." },
                    { 12, 3, "5", "(1 + 2i)(3 − i) = 3 − i + 6i − 2i² = 5 + 5i, de partie réelle 5.", 1m, "Donner la partie réelle de (1 + 2i)(3 − i)." },
                    { 13, 4, "6", "f'(x) = 2x, donc f'(3) = 6.", 1m, "Soit f(x) = x². Calculer f'(3)." },
                    { 14, 4, "5", "f'(x) = 5 pour tout x.", 1m, "Soit f(x) = 5x − 7. Calculer f'(2)." },
                    { 15, 4, "12", "f'(x) = 3x², donc f'(2) = 12.", 1m, "Soit f(x) = x³. Calculer f'(2)." },
                    { 16, 4, "3", "f'(x) = 2x − 6 = 0 donne x = 3.", 1m, "Soit f(x) = x² − 6x. Pour quelle valeur de x a-t-on f'(x) = 0 ?" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attempts_ChapterId",
                table: "Attempts",
                column: "ChapterId");

            migrationBuilder.CreateIndex(
                name: "IX_Attempts_StudentId",
                table: "Attempts",
                column: "StudentId");

            migrationBuilder.CreateIndex(
                name: "IX_Chapters_Title",
                table: "Chapters",
                column: "Title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Exercises_ChapterId",
                table: "Exercises",
                column: "ChapterId");

            migrationBuilder.CreateIndex(
                name: "IX_StudentAnswers_AttemptId_ExerciseId",
                table: "StudentAnswers",
                columns: new[] { "AttemptId", "ExerciseId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentAnswers_ExerciseId",
                table: "StudentAnswers",
                column: "ExerciseId");

            migrationBuilder.CreateIndex(
                name: "IX_Students_Email",
                table: "Students",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "StudentAnswers");

            migrationBuilder.DropTable(
                name: "Attempts");

            migrationBuilder.DropTable(
                name: "Exercises");

            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Chapters");
        }
    }
}
