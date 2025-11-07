using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

public class ViolationController : Controller
{
    private readonly LibraryContext _context;
    public ViolationController(LibraryContext context)
    {
        _context = context;
    }

    // ADMIN – Danh sách phiếu vi phạm
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        var violations = await _context.Violations
            .Include(v => v.Reader)
            .OrderByDescending(v => v.ViolationDate)
            .ToListAsync();

        return View(violations);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        // Chỉ load độc giả từng mượn sách
        var readersWithBorrows = _context.Readers
            .Where(r => r.Borrows.Any())
            .Select(r => new { r.ReaderID, r.FullName })
            .ToList();

        ViewBag.Readers = new SelectList(readersWithBorrows, "ReaderID", "FullName");

        ViewBag.Books = new List<SelectListItem>(); 

        return View();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int ReaderID, int[] selectedBooks, string[] descriptions, decimal[] fines, string? Note)
    {
        if (ReaderID == 0)
        {
            ModelState.AddModelError("ReaderID", "Vui lòng chọn độc giả.");
        }
        if (selectedBooks == null || selectedBooks.Length == 0)
        {
            ModelState.AddModelError("", "Vui lòng chọn ít nhất một sách vi phạm.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Readers = new SelectList(_context.Readers.ToList(), "ReaderID", "FullName", ReaderID);
            ViewBag.Books = _context.Books.ToList();
            return View();
        }

        decimal totalFine = fines.Sum();

        var violation = new Violation
        {
            ReaderID = ReaderID,
            ViolationDate = DateTime.Now,
            TotalFine = totalFine,
            Note = Note ?? "",
            Status = "Chưa xử lý"
        };

        _context.Violations.Add(violation);
        await _context.SaveChangesAsync();

        for (int i = 0; i < selectedBooks.Length/2 ; i++)
        {
            _context.ViolationDetails.Add(new ViolationDetail
            {
                ViolationID = violation.ViolationID,
                BookID = selectedBooks[i],
                Description = descriptions[i],
                FineAmount = fines[i]
            });
        }

        await _context.SaveChangesAsync();
        ViewData["Success"] = "Đã tạo phiếu vi phạm thành công!";
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Roles = "Reader")]
    public async Task<IActionResult> History()
    {
        var readerId = int.Parse(User.FindFirst("ReaderID")?.Value);
        if (readerId == null)
            return RedirectToAction("Login", "Account");

        var list = await _context.Violations
            .Include(v => v.ViolationDetails)
                .ThenInclude(d => d.Book)
            .Where(v => v.ReaderID == readerId)
            .OrderByDescending(v => v.ViolationDate)
            .ToListAsync();

        return View(list);
    }
}
