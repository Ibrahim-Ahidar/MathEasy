using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace MathEasy_EtudeDesFonctions.Services;

public static class DbMessages
{
    public const string Unavailable =
        "La base de données est indisponible. Vérifiez que SQL Server est démarré, la chaîne de connexion et les migrations.";

    // 2601 et 2627 : violation d'un index ou d'une contrainte unique.
    public static bool IsDuplicate(DbUpdateException exception) =>
        exception.InnerException is SqlException { Number: 2601 or 2627 };

    // 547 : violation d'une clé étrangère.
    public static bool IsMissingReference(DbUpdateException exception) =>
        exception.InnerException is SqlException { Number: 547 };
}
