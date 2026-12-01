namespace MonApp.Core.Models;

public class Authorization
{
    public string CardNumber { get; set; } = "";

    public int Id { get; set; }

    public DateTime DateOfIssue { get; set; }

    public int Level { get; set; }
}
