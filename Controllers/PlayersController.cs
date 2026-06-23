using Microsoft.AspNetCore.Mvc;
using Vesus.Services;

namespace Vesus.Controllers;

public class PlayersController : Controller
{
    public IActionResult Index(string? q)
    {
        var players = TournamentService.GetAllPlayers();
        if (!string.IsNullOrWhiteSpace(q))
            players = players.Where(p => p.FullName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                                         (p.FideId != null && p.FideId.Contains(q))).ToList();
        ViewBag.Query = q;
        return View(players);
    }
}
