using System.Globalization;

namespace MathEasy_EtudeDesFonctions.Services;

public sealed record ComplexResult(
    double RealCoordinate,
    double ImaginaryCoordinate,
    string AlgebraicForm,
    string RealPart,
    string ImaginaryPart,
    string Conjugate,
    string Modulus,
    string Product,
    string ArgumentRadians,
    string ArgumentDegrees,
    string TrigonometricForm);

public sealed class ComplexCalculator
{
    // z = a + ib
    public ComplexResult Calculate(double x, double y)
    {
        double modulus = Math.Sqrt(x * x + y * y);

        string argumentRadians;
        string argumentDegrees;
        string trigonometricForm;

        // Argument and trigonometric form
        if (x == 0 && y == 0)
        {
            argumentRadians = "Undefined";
            argumentDegrees = "Undefined";
            trigonometricForm = "Undefined (z = 0)";
        }
        else
        {
            double theta = Math.Atan2(y, x);
            double degrees = theta * 180.0 / Math.PI;

            argumentRadians = Format(theta);
            argumentDegrees = Format(degrees);
            trigonometricForm =
                $"{Format(modulus)} (cos({Format(theta)}) + i sin({Format(theta)}))";
        }

        return new ComplexResult(
            x,
            y,
            FormatComplex(x, y),
            Format(x),
            Format(y),
            FormatComplex(x, -y),        // z̄ = a - ib
            Format(modulus),             // |z| = sqrt(a² + b²)
            Format(x * x + y * y),       // z × z̄ = a² + b²
            argumentRadians,
            argumentDegrees,
            trigonometricForm);
    }

    private static string Format(double value) =>
        value.ToString("0.####", CultureInfo.InvariantCulture);

    private static string FormatComplex(double real, double imaginary)
    {
        if (imaginary == 0)
            return Format(real);

        if (real == 0)
        {
            if (imaginary == 1) return "i";
            if (imaginary == -1) return "-i";
            return Format(imaginary) + "i";
        }

        string sign = imaginary >= 0 ? " + " : " - ";
        double absoluteImaginary = Math.Abs(imaginary);

        string imaginaryText = absoluteImaginary == 1
            ? "i"
            : Format(absoluteImaginary) + "i";

        return Format(real) + sign + imaginaryText;
    }
}
