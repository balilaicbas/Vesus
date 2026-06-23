using Microsoft.AspNetCore.Mvc;
using Vesus.Services;

namespace Vesus.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        var upcoming = TournamentService.GetAll()
            .Where(t => t.Status != Models.TournamentStatus.Finished)
            .OrderBy(t => t.StartDate)
            .Take(4)
            .ToList();
        ViewBag.UpcomingTournaments = upcoming;
        ViewBag.TotalTournaments = TournamentService.GetAll().Count;
        ViewBag.TotalPlayers = TournamentService.GetAllPlayers().Count;
        return View();
    }

    public IActionResult Error() => View();
}
