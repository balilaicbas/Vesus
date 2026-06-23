namespace Vesus.Models;

public enum TournamentStatus { Upcoming, Open, Ongoing, Finished }
public enum TimeControl { Bullet, Blitz, Rapid, Classical }

public class Tournament
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string City { get; set; } = "";
    public string Country { get; set; } = "";
    public string CountryCode { get; set; } = "";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public TimeControl TimeControl { get; set; }
    public string Format { get; set; } = "Swiss";
    public int Rounds { get; set; }
    public int MaxPlayers { get; set; }
    public int RegisteredPlayers { get; set; }
    public TournamentStatus Status { get; set; }
    public bool FideRated { get; set; }
    public decimal EntryFee { get; set; }
    public string Description { get; set; } = "";
    public string OrganizerName { get; set; } = "";
    public string Venue { get; set; } = "";
    public List<Player> Players { get; set; } = new();
    public List<Standing> Standings { get; set; } = new();
    public List<Round> Rounds_ { get; set; } = new();
}
