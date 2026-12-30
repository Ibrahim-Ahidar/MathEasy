namespace MathEasy_EtudeDesFonctions.Models;

public class StudentAnswer
{
    public int Id { get; set; }
    public int AttemptId { get; set; }
    public Attempt Attempt { get; set; } = null!;
    public int ExerciseId { get; set; }
    public Exercise Exercise { get; set; } = null!;
    public string Answer { get; set; } = "";
    public bool IsCorrect { get; set; }
}
