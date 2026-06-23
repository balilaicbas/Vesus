using Vesus.Models;

namespace Vesus.Services;

public static class TournamentService
{
    private static readonly List<Player> _players = new()
    {
        new() { Id=1, Name="Magnus", Surname="Carlsen", FideId="1503014", FideRating=2830, Country="Norway", CountryCode="NO", Title="GM" },
        new() { Id=2, Name="Fabiano", Surname="Caruana", FideId="2020009", FideRating=2805, Country="United States", CountryCode="US", Title="GM" },
        new() { Id=3, Name="Hikaru", Surname="Nakamura", FideId="2016192", FideRating=2794, Country="United States", CountryCode="US", Title="GM" },
        new() { Id=4, Name="Arjun", Surname="Erigaisi", FideId="35009192", FideRating=2778, Country="India", CountryCode="IN", Title="GM" },
        new() { Id=5, Name="Wei", Surname="Yi", FideId="8603820", FideRating=2762, Country="China", CountryCode="CN", Title="GM" },
        new() { Id=6, Name="Luca", Surname="Moroni", FideId="801321", FideRating=2591, Country="Italy", CountryCode="IT", Title="GM" },
        new() { Id=7, Name="Alberto", Surname="David", FideId="809764", FideRating=2548, Country="Italy", CountryCode="IT", Title="GM" },
        new() { Id=8, Name="Giovanni", Surname="Vescovi", FideId="2100019", FideRating=2523, Country="Brazil", CountryCode="BR", Title="GM" },
        new() { Id=9, Name="Sara", Surname="Khadem", FideId="22260049", FideRating=2466, Country="Iran", CountryCode="IR", Title="IM" },
        new() { Id=10, Name="Marco", Surname="Riva", FideId="822175", FideRating=2201, Country="Italy", CountryCode="IT", Title="FM" },
    };

    public static readonly List<Tournament> Tournaments = new()
    {
        new Tournament
        {
            Id = 1,
            Name = "4° Festival Internazionale Città di Gubbio",
            City = "Gubbio",
            Country = "Italy",
            CountryCode = "IT",
            StartDate = new DateTime(2026, 7, 10),
            EndDate = new DateTime(2026, 7, 17),
            TimeControl = TimeControl.Classical,
            Format = "Swiss",
            Rounds = 9,
            MaxPlayers = 200,
            RegisteredPlayers = 87,
            Status = TournamentStatus.Open,
            FideRated = true,
            EntryFee = 40,
            Description = "Il 4° Festival Internazionale Città di Gubbio si svolgerà nel meraviglioso centro storico di Gubbio. Il torneo principale è valido per la valutazione FIDE e per i titoli IM/GM.",
            OrganizerName = "ASD Scacchi Gubbio",
            Venue = "Palazzo dei Consoli, Piazza Grande",
            Players = _players.Take(6).ToList(),
            Standings = GetSampleStandings(_players.Take(6).ToList()),
            Rounds_ = GetSampleRounds(_players.Take(6).ToList())
        },
        new Tournament
        {
            Id = 2,
            Name = "1° Torneo Open di Roma",
            City = "Roma",
            Country = "Italy",
            CountryCode = "IT",
            StartDate = new DateTime(2026, 7, 20),
            EndDate = new DateTime(2026, 7, 23),
            TimeControl = TimeControl.Rapid,
            Format = "Swiss",
            Rounds = 7,
            MaxPlayers = 150,
            RegisteredPlayers = 43,
            Status = TournamentStatus.Open,
            FideRated = true,
            EntryFee = 25,
            Description = "Torneo open di scacchi rapidi nel cuore di Roma. Aperto a tutti i giocatori con rating FIDE o nazionale.",
            OrganizerName = "Circolo Scacchi Roma",
            Venue = "Centro Culturale Europeo, Via Nazionale 194",
            Players = _players.Skip(2).Take(6).ToList(),
            Standings = GetSampleStandings(_players.Skip(2).Take(6).ToList()),
            Rounds_ = new()
        },
        new Tournament
        {
            Id = 3,
            Name = "Campionato Italiano Assoluto 2026",
            City = "Napoli",
            Country = "Italy",
            CountryCode = "IT",
            StartDate = new DateTime(2026, 6, 1),
            EndDate = new DateTime(2026, 6, 14),
            TimeControl = TimeControl.Classical,
            Format = "Round Robin",
            Rounds = 11,
            MaxPlayers = 12,
            RegisteredPlayers = 12,
            Status = TournamentStatus.Finished,
            FideRated = true,
            EntryFee = 0,
            Description = "Il Campionato Italiano Assoluto è il più importante torneo scacchistico nazionale.",
            OrganizerName = "Federazione Scacchistica Italiana",
            Venue = "Grand Hotel Vesuvio",
            Players = _players.Take(8).ToList(),
            Standings = GetSampleStandings(_players.Take(8).ToList()),
            Rounds_ = GetSampleRounds(_players.Take(8).ToList())
        },
        new Tournament
        {
            Id = 4,
            Name = "Milano Blitz Open",
            City = "Milano",
            Country = "Italy",
            CountryCode = "IT",
            StartDate = new DateTime(2026, 8, 5),
            EndDate = new DateTime(2026, 8, 5),
            TimeControl = TimeControl.Blitz,
            Format = "Swiss",
            Rounds = 9,
            MaxPlayers = 100,
            RegisteredPlayers = 12,
            Status = TournamentStatus.Open,
            FideRated = true,
            EntryFee = 15,
            Description = "Torneo blitz serale nel centro di Milano. Formula accelerata, 9 turni svizzeri.",
            OrganizerName = "Chess Club Milano",
            Venue = "Casa degli Scacchi, Via Brera 12",
            Players = new(),
            Standings = new(),
            Rounds_ = new()
        },
        new Tournament
        {
            Id = 5,
            Name = "Open Internazionale Città di Venezia",
            City = "Venezia",
            Country = "Italy",
            CountryCode = "IT",
            StartDate = new DateTime(2026, 9, 12),
            EndDate = new DateTime(2026, 9, 19),
            TimeControl = TimeControl.Classical,
            Format = "Swiss",
            Rounds = 9,
            MaxPlayers = 180,
            RegisteredPlayers = 5,
            Status = TournamentStatus.Upcoming,
            FideRated = true,
            EntryFee = 45,
            Description = "Torneo internazionale nella splendida cornice di Venezia.",
            OrganizerName = "Venezia Chess ASD",
            Venue = "Palazzo Ducale, San Marco",
            Players = new(),
            Standings = new(),
            Rounds_ = new()
        },
    };

    private static List<Standing> GetSampleStandings(List<Player> players)
    {
        var rnd = new Random(42);
        return players.Select((p, i) => new Standing
        {
            Rank = i + 1,
            Player = p,
            Points = Math.Round(players.Count - i - 0.5 * rnd.NextDouble(), 1),
            Buchholz = Math.Round(30 - i * 1.5 + rnd.NextDouble() * 2, 2),
            BuchholzCut1 = Math.Round(25 - i * 1.2 + rnd.NextDouble() * 2, 2),
            SonnenbornBerger = Math.Round(20 - i * 1.8 + rnd.NextDouble() * 3, 2),
            Wins = players.Count - i - 1,
            Draws = 1,
            Losses = i
        }).ToList();
    }

    private static List<Round> GetSampleRounds(List<Player> players)
    {
        var rounds = new List<Round>();
        for (int r = 1; r <= 3; r++)
        {
            var round = new Round { Number = r, Date = DateTime.Now.AddDays(-3 + r), IsComplete = r < 3 };
            for (int b = 0; b < players.Count / 2; b++)
            {
                round.Pairings.Add(new Pairing
                {
                    Board = b + 1,
                    White = players[b * 2],
                    Black = players[b * 2 + 1],
                    Result = r < 3 ? (b % 3 == 0 ? "1-0" : b % 3 == 1 ? "0-1" : "½-½") : "*"
                });
            }
            rounds.Add(round);
        }
        return rounds;
    }

    public static List<Tournament> GetAll() => Tournaments;

    public static Tournament? GetById(int id) => Tournaments.FirstOrDefault(t => t.Id == id);

    public static List<Tournament> Search(string? query, string? status, string? timeControl, string? country)
    {
        var q = Tournaments.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(query))
            q = q.Where(t => t.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                              t.City.Contains(query, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<TournamentStatus>(status, out var s))
            q = q.Where(t => t.Status == s);
        if (!string.IsNullOrWhiteSpace(timeControl) && Enum.TryParse<TimeControl>(timeControl, out var tc))
            q = q.Where(t => t.TimeControl == tc);
        if (!string.IsNullOrWhiteSpace(country))
            q = q.Where(t => t.CountryCode == country);
        return q.OrderBy(t => t.StartDate).ToList();
    }

    public static List<Player> GetAllPlayers() => _players;
}
