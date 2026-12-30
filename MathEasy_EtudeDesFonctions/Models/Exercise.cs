namespace MathEasy_EtudeDesFonctions.Models;

public class Exercise
{
    public int Id { get; set; }
    public int ChapterId { get; set; }
    public Chapter Chapter { get; set; } = null!;
    public string Statement { get; set; } = "";
    public string CorrectAnswer { get; set; } = "";
    public string Explanation { get; set; } = "";
    public decimal Points { get; set; }
}
