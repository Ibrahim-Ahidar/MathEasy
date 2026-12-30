using System.Globalization;
using System.Text;

namespace MathEasy_EtudeDesFonctions.Services;

public sealed record ValuePoint(string X, string Y);

public sealed class ParabolaStudy
{
    public double A { get; init; }
    public bool IsCalculated { get; init; }
    public string ErrorMessage { get; init; } = "";
    public string FunctionExpression { get; init; } = "";
    public string AlphaText { get; init; } = "";
    public string BetaText { get; init; } = "";
    public string Opening { get; init; } = "";
    public string Extremum { get; init; } = "";
    public string Variations { get; init; } = "";
    public string CanonicalExpression { get; init; } = "";
    public string GraphSvg { get; init; } = "";
    public IReadOnlyList<ValuePoint> ValueTable { get; init; } = [];
}

public sealed class ParabolaService
{
    private static double F(double A, double B, double C, double x) => A * x * x + B * x + C;

    public ParabolaStudy Study(double A, double B, double C)
    {
        if (A == 0)
        {
            return new ParabolaStudy { A = A, ErrorMessage = "Le coefficient a doit être différent de zéro." };
        }

        double alpha = -B / (2 * A);
        double beta = F(A, B, C, alpha);
        string alphaText = Format(alpha);
        string betaText = Format(beta);

        string functionExpression = $"f(x) = {Format(A)}x² {SignedTerm(B, "x")} {SignedTerm(C, "")}";
        string opening = A > 0 ? "Vers le haut (a > 0)." : "Vers le bas (a < 0).";
        string extremum = A > 0 ? $"Minimum égal à {Format(beta)} atteint en x = {Format(alpha)}."
                         : $"Maximum égal à {Format(beta)} atteint en x = {Format(alpha)}.";
        string variations = A > 0
            ? $"Décroissante sur ]−∞ ; {Format(alpha)}], puis croissante sur [{Format(alpha)} ; +∞[."
            : $"Croissante sur ]−∞ ; {Format(alpha)}], puis décroissante sur [{Format(alpha)} ; +∞[.";

        string canonicalExpression = $"f(x) = {Format(A)}(x − ({Format(alpha)}))² + ({Format(beta)})";

        var valueTable = new List<ValuePoint>();
        for (int i = -5; i <= 5; i++)
        {
            double x = alpha + i;
            valueTable.Add(new ValuePoint(Format(x), Format(F(A, B, C, x))));
        }

        return new ParabolaStudy
        {
            A = A,
            IsCalculated = true,
            FunctionExpression = functionExpression,
            AlphaText = alphaText,
            BetaText = betaText,
            Opening = opening,
            Extremum = extremum,
            Variations = variations,
            CanonicalExpression = canonicalExpression,
            ValueTable = valueTable,
            GraphSvg = DrawGraph(A, B, C, alpha, beta)
        };
    }

    private static string Format(double value) =>
        value.ToString("0.##", CultureInfo.CurrentCulture);

    // Nombres écrits dans le SVG : toujours avec un point décimal.
    private static string Svg(double value) =>
        value.ToString("0.##", CultureInfo.InvariantCulture);

    private static string SignedTerm(double value, string variable)
    {
        string sign = value >= 0 ? "+" : "−";
        return $"{sign} {Format(Math.Abs(value))}{variable}";
    }

    private static string DrawGraph(double A, double B, double C, double alpha, double beta)
    {
        const int width = 800, height = 500;
        const double left = 60, right = 750, top = 35, bottom = 455;
        double xmin = alpha - 5, xmax = alpha + 5;

        var sampled = new List<(double x, double y)>();
        for (int i = 0; i <= 500; i++)
        {
            double x = xmin + (xmax - xmin) * i / 500.0;
            sampled.Add((x, F(A, B, C, x)));
        }

        double ymin = sampled.Min(p => p.y);
        double ymax = sampled.Max(p => p.y);
        if (Math.Abs(ymax - ymin) < 1e-9) { ymin -= 1; ymax += 1; }
        double padding = (ymax - ymin) * 0.12;
        ymin -= padding; ymax += padding;

        double X(double x) => left + (x - xmin) * (right - left) / (xmax - xmin);
        double Y(double y) => bottom - (y - ymin) * (bottom - top) / (ymax - ymin);

        var svg = new StringBuilder();
        svg.Append(CultureInfo.InvariantCulture, $"<svg xmlns='http://www.w3.org/2000/svg' width='100%' viewBox='0 0 {width} {height}'>");
        svg.Append("<rect width='800' height='500' fill='white'/>");

        // Grid and labels
        for (int i = 0; i <= 10; i++)
        {
            double x = xmin + (xmax - xmin) * i / 10.0;
            double px = X(x);
            svg.Append(CultureInfo.InvariantCulture, $"<line x1='{px:F2}' y1='{top}' x2='{px:F2}' y2='{bottom}' stroke='#e5e7eb'/>");
            svg.Append(CultureInfo.InvariantCulture, $"<text x='{px:F2}' y='478' text-anchor='middle' font-size='11' fill='#374151'>{Format(x)}</text>");
        }
        for (int i = 0; i <= 8; i++)
        {
            double y = ymin + (ymax - ymin) * i / 8.0;
            double py = Y(y);
            svg.Append(CultureInfo.InvariantCulture, $"<line x1='{left}' y1='{py:F2}' x2='{right}' y2='{py:F2}' stroke='#e5e7eb'/>");
            svg.Append(CultureInfo.InvariantCulture, $"<text x='35' y='{py + 4:F2}' text-anchor='middle' font-size='11' fill='#374151'>{Format(y)}</text>");
        }

        // Axes, if they are inside the visible frame
        if (ymin <= 0 && ymax >= 0)
            svg.Append(CultureInfo.InvariantCulture, $"<line x1='{left}' y1='{Y(0):F2}' x2='{right}' y2='{Y(0):F2}' stroke='#111827' stroke-width='2'/>");
        if (xmin <= 0 && xmax >= 0)
            svg.Append(CultureInfo.InvariantCulture, $"<line x1='{X(0):F2}' y1='{top}' x2='{X(0):F2}' y2='{bottom}' stroke='#111827' stroke-width='2'/>");

        // Symmetry axis
        svg.Append(CultureInfo.InvariantCulture, $"<line x1='{X(alpha):F2}' y1='{top}' x2='{X(alpha):F2}' y2='{bottom}' stroke='#d97706' stroke-width='2' stroke-dasharray='7 5'/>");
        svg.Append(CultureInfo.InvariantCulture, $"<text x='{X(alpha) + 8:F2}' y='{top + 18}' fill='#d97706' font-size='14'>x = α</text>");

        // Parabola
        var path = new StringBuilder();
        for (int i = 0; i < sampled.Count; i++)
        {
            double px = X(sampled[i].x), py = Y(sampled[i].y);
            path.Append(i == 0 ? "M " : " L ");
            path.Append(CultureInfo.InvariantCulture, $"{px:F2} {py:F2}");
        }
        svg.Append(CultureInfo.InvariantCulture, $"<path d='{path}' fill='none' stroke='#2563eb' stroke-width='3'/>");

        // Vertex marker and label
        svg.Append(CultureInfo.InvariantCulture, $"<circle cx='{X(alpha):F2}' cy='{Y(beta):F2}' r='5' fill='#dc2626'/>");
        svg.Append(CultureInfo.InvariantCulture, $"<text x='{X(alpha) + 10:F2}' y='{Y(beta) - 12:F2}' fill='#dc2626' font-size='14' font-weight='bold'>Ω({Format(alpha)} ; {Format(beta)})</text>");
        svg.Append("<text x='755' y='490' font-size='14' fill='#111827'>x</text>");
        svg.Append("<text x='12' y='22' font-size='14' fill='#111827'>y = f(x)</text>");
        svg.Append("</svg>");
        return svg.ToString();
    }
}
