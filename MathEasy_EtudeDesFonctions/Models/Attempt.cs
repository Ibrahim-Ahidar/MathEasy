namespace MathEasy_EtudeDesFonctions.Models;

public class Attempt
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int ChapterId { get; set; }
    public Chapter Chapter { get; set; } = null!;
    public DateTime StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public decimal Score { get; set; }
    public List<StudentAnswer> Answers { get; set; } = [];
}
