using Microsoft.AspNetCore.Mvc;
using Vesus.Models;
using Vesus.Services;

namespace Vesus.Controllers;

public class TournamentsController : Controller
{
    public IActionResult Index(string? q, string? status, string? timeControl, string? country)
    {
        var results = TournamentService.Search(q, status, timeControl, country);
        ViewBag.Query = q;
        ViewBag.Status = status;
        ViewBag.TimeControl = timeControl;
        ViewBag.Country = country;
        return View(results);
    }

    public IActionResult Details(int id, string tab = "info")
    {
        var tournament = TournamentService.GetById(id);
        if (tournament == null) return NotFound();
        ViewBag.Tab = tab;
        return View(tournament);
    }

    [HttpGet]
    public IActionResult Register(int id)
    {
        var tournament = TournamentService.GetById(id);
        if (tournament == null) return NotFound();
        ViewBag.Tournament = tournament;
        return View(new Registration { TournamentId = id });
    }

    [HttpPost]
    public IActionResult Register(Registration model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Tournament = TournamentService.GetById(model.TournamentId);
            return View(model);
        }
        TempData["Success"] = $"Registrazione completata per {model.FirstName} {model.LastName}!";
        return RedirectToAction("Details", new { id = model.TournamentId });
    }
}
