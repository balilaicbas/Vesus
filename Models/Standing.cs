namespace Vesus.Models;

public class Standing
{
    public int Rank { get; set; }
    public Player Player { get; set; } = new();
    public double Points { get; set; }
    public double Buchholz { get; set; }
    public double BuchholzCut1 { get; set; }
    public double SonnenbornBerger { get; set; }
    public int Wins { get; set; }
    public int Draws { get; set; }
    public int Losses { get; set; }
}
