using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tiya.Context; // Убедитесь, что путь к вашему AppDbContext верен
using Tiya.Models;

namespace Tiya.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // Ваша строка кода: загружаем события, их категории и сортируем по дате
        var events = await _context.Events
            .Include(e => e.Category)
            .OrderBy(e => e.EventDate)
            .ToListAsync();

        return View(events); // Передаем список в View
    }
}