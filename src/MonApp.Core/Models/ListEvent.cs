namespace MonApp.Core.Models;

public class ListEvent
{
    public string CardNumber { get; set; } = "";

    public int Id { get; set; }

    public DateTime DateEvent { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? CanceledDate { get; set; }

    public string Maker { get; set; } = "";
}
