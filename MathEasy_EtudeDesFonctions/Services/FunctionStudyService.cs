using System.Globalization;
using System.Text;

namespace MathEasy_EtudeDesFonctions.Services;

public sealed record FunctionStudy(string FunctionName, string Domaine, string Parite, string GraphSvg);

public sealed class FunctionStudyService
{
    private static double F(string choice, double x)
    {
        switch (choice)
        {
            case "x2":
                return x * x;

            case "x3":
                return x * x * x;

            case "x2plus1":
                return x * x + 1;

            case "inverse":
                return 1 / x;

            case "sqrt":
                return Math.Sqrt(x);

            case "sin":
                return Math.Sin(x);

            case "cos":
                return Math.Cos(x);

            case "abs":
                return Math.Abs(x);

            case "x2plusx":
                return x * x + x;

            default:
                return 0;
        }
    }

    public FunctionStudy Etudier(string choice)
    {
        // Valeurs par défaut (celles de la page d'origine)
        string functionName = "f(x) = x²";
        string domaine = "Domaine : R";
        string parite = "";

        // Etude du domaine et de la parite
        switch (choice)
        {
            case "x2":
                functionName = "f(x) = x²";
                domaine = "Domaine de définition : R";
                parite = "La fonction est PAIRE.";
                break;

            case "x3":
                functionName = "f(x) = x³";
                domaine = "Domaine de définition : R";
                parite = "La fonction est IMPAIRE.";
                break;

            case "x2plus1":
                functionName = "f(x) = x² + 1";
                domaine = "Domaine de définition : R";
                parite = "La fonction est PAIRE.";
                break;

            case "inverse":
                functionName = "f(x) = 1/x";
                domaine = "Domaine : R \\ {0}";
                parite = "La fonction est IMPAIRE.";
                break;

            case "sqrt":
                functionName = "f(x) = √x";
                domaine = "Domaine : [0, +∞[";
                parite = "La fonction n'est ni paire ni impaire.";
                break;

            case "sin":
                functionName = "f(x) = sin(x)";
                domaine = "Domaine de définition : R";
                parite = "La fonction est IMPAIRE.";
                break;

            case "cos":
                functionName = "f(x) = cos(x)";
                domaine = "Domaine de définition : R";
                parite = "La fonction est PAIRE.";
                break;

            case "abs":
                functionName = "f(x) = |x|";
                domaine = "Domaine de définition : R";
                parite = "La fonction est PAIRE.";
                break;

            case "x2plusx":
                functionName = "f(x) = x² + x";
                domaine = "Domaine de définition : R";
                parite = "La fonction n'est ni paire ni impaire.";
                break;
        }

        return new FunctionStudy(functionName, domaine, parite, DessinerGraphique(choice));
    }

    private static string DessinerGraphique(string choice)
    {
        double xmin = -10;
        double xmax = 10;
        double ymin = -12;
        double ymax = 12;

        double X(double x)
        {
            return 50 + (x - xmin) * 700 / (xmax - xmin);
        }

        double Y(double y)
        {
            return 250 - y * 200 / (ymax - ymin);
        }

        StringBuilder svg = new StringBuilder();

        svg.Append("<svg xmlns='http://www.w3.org/2000/svg' ");
        svg.Append("width='100%' viewBox='0 0 800 500'>");

        svg.Append("<rect width='800' height='500' fill='white'/>");

        // Grille
        for (int i = -10; i <= 10; i++)
        {
            double px = X(i);

            svg.Append(CultureInfo.InvariantCulture,
                $"<line x1='{px}' y1='30' x2='{px}' y2='470' " +
                $"stroke='#e5e7eb' stroke-width='1'/>");

            svg.Append(CultureInfo.InvariantCulture,
                $"<text x='{px}' y='270' font-size='11' " +
                $"text-anchor='middle' fill='#374151'>{i}</text>");
        }

        for (int i = -10; i <= 10; i += 2)
        {
            double py = Y(i);

            svg.Append(CultureInfo.InvariantCulture,
                $"<line x1='50' y1='{py}' x2='750' y2='{py}' " +
                $"stroke='#e5e7eb' stroke-width='1'/>");

            svg.Append(CultureInfo.InvariantCulture,
                $"<text x='35' y='{py + 4}' font-size='11' " +
                $"text-anchor='middle' fill='#374151'>{i}</text>");
        }

        // Axes
        svg.Append(CultureInfo.InvariantCulture,
            $"<line x1='50' y1='{Y(0)}' x2='750' y2='{Y(0)}' " +
            $"stroke='black' stroke-width='2'/>");

        svg.Append(CultureInfo.InvariantCulture,
            $"<line x1='{X(0)}' y1='30' x2='{X(0)}' y2='470' " +
            $"stroke='black' stroke-width='2'/>");

        svg.Append(
            "<text x='755' y='270' font-size='16'>x</text>");

        svg.Append(
            "<text x='410' y='20' font-size='16'>y = f(x)</text>");

        // Courbe
        StringBuilder path = new StringBuilder();

        bool debut = true;
        double previousY = 0;

        for (double x = -10; x <= 10; x += 0.02)
        {
            try
            {
                if (choice == "sqrt" && x < 0)
                {
                    debut = true;
                    continue;
                }

                if (choice == "inverse" &&
                    Math.Abs(x) < 0.02)
                {
                    debut = true;
                    continue;
                }

                double y = F(choice, x);

                if (double.IsNaN(y) ||
                    double.IsInfinity(y) ||
                    y < ymin || y > ymax)
                {
                    debut = true;
                    continue;
                }

                double px = X(x);
                double py = Y(y);

                if (!debut &&
                    Math.Abs(py - previousY) > 80)
                {
                    debut = true;
                }

                string sx = px.ToString(
                    "0.00", CultureInfo.InvariantCulture);

                string sy = py.ToString(
                    "0.00", CultureInfo.InvariantCulture);

                if (debut)
                {
                    path.Append($"M {sx} {sy} ");
                    debut = false;
                }
                else
                {
                    path.Append($"L {sx} {sy} ");
                }

                previousY = py;
            }
            catch
            {
                debut = true;
            }
        }

        svg.Append(CultureInfo.InvariantCulture,
            $"<path d='{path}' fill='none' " +
            $"stroke='#2563eb' stroke-width='3' " +
            $"stroke-linejoin='round'/>");

        svg.Append("</svg>");

        return svg.ToString();
    }
}
