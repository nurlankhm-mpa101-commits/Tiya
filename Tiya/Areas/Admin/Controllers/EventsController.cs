using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Tiya.Context; 
using Tiya.Models;
using Tiya.ViewModels;

[Area("Admin")]
public class EventsController : Controller
{
    private readonly AppDbContext _context;
    private readonly IWebHostEnvironment _env;

    public EventsController(AppDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var events = await _context.Events.Include(e => e.Category).ToListAsync();
        return View(events);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var vm = new EventCreateVM
        {
            Categories = new SelectList(_context.Categories, "Id", "Name")
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EventCreateVM model)
    {
        if (ModelState.IsValid)
        {
            string fileName = await UploadFile(model.ImageFile);

            Event newEvent = new Event
            {
                Title = model.Title,
                Description = model.Description,
                EventDate = model.EventDate,
                TicketPrice = model.TicketPrice,
                CategoryId = model.CategoryId,
                ImagePath = fileName
            };

            _context.Events.Add(newEvent);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        model.Categories = new SelectList(_context.Categories, "Id", "Name");
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Update(int id)
    {
        var ev = await _context.Events.FindAsync(id);
        if (ev == null) return NotFound();

        var vm = new EventCreateVM 
        {
            Title = ev.Title,
            Description = ev.Description,
            EventDate = ev.EventDate,
            TicketPrice = ev.TicketPrice,
            CategoryId = ev.CategoryId,
            Categories = new SelectList(_context.Categories, "Id", "Name")
        };
        ViewBag.CurrentImage = ev.ImagePath;
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, EventCreateVM model)
    {
        var ev = await _context.Events.FindAsync(id);
        if (ev == null) return NotFound();

        if (ModelState.IsValid)
        {
            if (model.ImageFile != null)
            {
                DeleteFile(ev.ImagePath);
                ev.ImagePath = await UploadFile(model.ImageFile);
            }

            ev.Title = model.Title;
            ev.Description = model.Description;
            ev.EventDate = model.EventDate;
            ev.TicketPrice = model.TicketPrice;
            ev.CategoryId = model.CategoryId;

            _context.Update(ev);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        model.Categories = new SelectList(_context.Categories, "Id", "Name");
        return View(model);
    }

    private async Task<string> UploadFile(IFormFile file)
    {
        if (file == null) return null;
        string folder = Path.Combine(_env.WebRootPath, "images/events");
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

        string uniqueName = Guid.NewGuid().ToString() + "_" + file.FileName;
        string filePath = Path.Combine(folder, uniqueName);

        using (var fs = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(fs);
        }
        return uniqueName;
    }

    private void DeleteFile(string fileName)
    {
        if (string.IsNullOrEmpty(fileName)) return;
        string path = Path.Combine(_env.WebRootPath, "images/events", fileName);
        if (System.IO.File.Exists(path)) System.IO.File.Delete(path);
    }
}