namespace MathEasy_EtudeDesFonctions.Models;

public class Chapter
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public int DisplayOrder { get; set; }
    public List<Exercise> Exercises { get; set; } = [];
    public List<Attempt> Attempts { get; set; } = [];
}
