namespace MathEasy_EtudeDesFonctions.Services;

public static class AnswerChecker
{
    // Ignore la casse et les espaces ; "," et "." sont équivalents, tout comme "−" et "-".
    public static string Normalize(string? answer) =>
        string.Concat((answer ?? "").Where(c => !char.IsWhiteSpace(c)))
            .Replace(',', '.')
            .Replace('−', '-')
            .ToLowerInvariant();

    public static bool IsCorrect(string? answer, string correctAnswer) =>
        Normalize(answer) == Normalize(correctAnswer);
}
