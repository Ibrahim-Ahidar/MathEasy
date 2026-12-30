using MathEasy_EtudeDesFonctions.Models;
using Microsoft.EntityFrameworkCore;

namespace MathEasy_EtudeDesFonctions.Data;

public static class SeedData
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Chapter>().HasData(
            new Chapter { Id = 1, DisplayOrder = 1, Title = "Étude de fonctions", Description = "Domaine de définition, parité et calcul d'images." },
            new Chapter { Id = 2, DisplayOrder = 2, Title = "Fonctions paraboliques", Description = "Sommet, discriminant et sens d'ouverture de f(x) = ax² + bx + c." },
            new Chapter { Id = 3, DisplayOrder = 3, Title = "Nombres complexes", Description = "Module, conjugué et opérations sur z = a + ib." },
            new Chapter { Id = 4, DisplayOrder = 4, Title = "Dérivées", Description = "Calcul de dérivées de fonctions polynômes." });

        modelBuilder.Entity<Exercise>().HasData(
            Item(1, 1, "Soit f(x) = 2x + 3. Calculer f(4).",
                "11", "f(4) = 2 × 4 + 3 = 11."),
            Item(2, 1, "La fonction f(x) = x² est-elle paire ou impaire ? Répondre par un seul mot.",
                "paire", "f(−x) = (−x)² = x² = f(x), donc f est paire."),
            Item(3, 1, "Quelle valeur de x est exclue du domaine de définition de f(x) = 1/(x − 2) ?",
                "2", "Le dénominateur x − 2 ne doit pas être nul, donc x ≠ 2."),
            Item(4, 1, "Soit f(x) = x² + x. Calculer f(−3).",
                "6", "f(−3) = (−3)² + (−3) = 9 − 3 = 6."),
            Item(5, 2, "Soit f(x) = x² − 4x + 3. Donner l'abscisse du sommet.",
                "2", "α = −b / (2a) = 4 / 2 = 2."),
            Item(6, 2, "Soit f(x) = x² − 4x + 3. Donner l'ordonnée du sommet.",
                "-1", "β = f(2) = 4 − 8 + 3 = −1."),
            Item(7, 2, "Calculer le discriminant de x² − 5x + 6.",
                "1", "Δ = b² − 4ac = 25 − 24 = 1."),
            Item(8, 2, "La parabole y = −2x² + 1 est-elle tournée vers le haut ou vers le bas ? Répondre par haut ou bas.",
                "bas", "Le coefficient a = −2 est négatif : la parabole est tournée vers le bas."),
            Item(9, 3, "Calculer le module de z = 3 + 4i.",
                "5", "|z| = √(3² + 4²) = √25 = 5."),
            Item(10, 3, "Donner le conjugué de z = 2 − 5i sous la forme a + bi.",
                "2+5i", "Le conjugué de a + ib est a − ib, donc 2 + 5i."),
            Item(11, 3, "Calculer i².",
                "-1", "Par définition, i² = −1."),
            Item(12, 3, "Donner la partie réelle de (1 + 2i)(3 − i).",
                "5", "(1 + 2i)(3 − i) = 3 − i + 6i − 2i² = 5 + 5i, de partie réelle 5."),
            Item(13, 4, "Soit f(x) = x². Calculer f'(3).",
                "6", "f'(x) = 2x, donc f'(3) = 6."),
            Item(14, 4, "Soit f(x) = 5x − 7. Calculer f'(2).",
                "5", "f'(x) = 5 pour tout x."),
            Item(15, 4, "Soit f(x) = x³. Calculer f'(2).",
                "12", "f'(x) = 3x², donc f'(2) = 12."),
            Item(16, 4, "Soit f(x) = x² − 6x. Pour quelle valeur de x a-t-on f'(x) = 0 ?",
                "3", "f'(x) = 2x − 6 = 0 donne x = 3."));
    }

    private static Exercise Item(int id, int chapterId, string statement, string answer, string explanation) =>
        new()
        {
            Id = id,
            ChapterId = chapterId,
            Statement = statement,
            CorrectAnswer = answer,
            Explanation = explanation,
            Points = 1m
        };
}
