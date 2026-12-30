namespace MathEasy_EtudeDesFonctions.Models;

// Une ligne du résultat de dbo.ProgressionEtudiant.
public class ChapterProgress
{
    public int ChapterId { get; set; }
    public string ChapterTitle { get; set; } = "";
    public int AttemptCount { get; set; }
    public decimal AverageScore { get; set; }
    public decimal BestScore { get; set; }
    public decimal MaxScore { get; set; }
}
