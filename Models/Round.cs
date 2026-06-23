namespace Vesus.Models;

public class Round
{
    public int Number { get; set; }
    public DateTime? Date { get; set; }
    public bool IsComplete { get; set; }
    public List<Pairing> Pairings { get; set; } = new();
}

public class Pairing
{
    public int Board { get; set; }
    public Player White { get; set; } = new();
    public Player Black { get; set; } = new();
    public string Result { get; set; } = "*";
}
