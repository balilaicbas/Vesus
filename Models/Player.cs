namespace Vesus.Models;

public class Player
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Surname { get; set; } = "";
    public string FullName => $"{Name} {Surname}";
    public string? FideId { get; set; }
    public int FideRating { get; set; }
    public int NationalRating { get; set; }
    public string Country { get; set; } = "";
    public string CountryCode { get; set; } = "";
    public string Title { get; set; } = "";
    public DateTime? BirthYear { get; set; }
    public string? Club { get; set; }
}
