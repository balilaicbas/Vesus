namespace Vesus.Models;

public class Registration
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Email { get; set; } = "";
    public string? FideId { get; set; }
    public string? Club { get; set; }
    public string Country { get; set; } = "";
    public int TournamentId { get; set; }
}
