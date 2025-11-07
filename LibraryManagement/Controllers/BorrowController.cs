using LibraryManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class BorrowController : Controller
{
    private readonly LibraryContext _context;

    public BorrowController(LibraryContext context)
    {
        _context = context;
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index()
    {
        var borrows = await _context.Borrows
            .Include(b => b.Reader)
            .OrderByDescending(b => b.BorrowDate)
            .ToListAsync();
        foreach (var b in _context.Borrows.Where(b => b.Status == "Đang mượn"))
        {
            if (DateTime.Now.Date > b.ReturnDate?.Date)
                b.Status = "Quá hạn";
        }
        await _context.SaveChangesAsync();
        return View(borrows);
    }

    [Authorize(Roles = "Reader")]
    public async Task<IActionResult> History()
    {
        int? readerId = int.Parse(User.FindFirst("ReaderID")?.Value);
        if (readerId == null)
            return RedirectToAction("Login", "Account");

        var history = await _context.Borrows
            .Include(b => b.BorrowDetails)
                .ThenInclude(d => d.Book)
            .Where(b => b.ReaderID == readerId)
            .OrderByDescending(b => b.BorrowDate)
            .ToListAsync();

        return View(history);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var borrow = await _context.Borrows
            .Include(b => b.Reader)
            .Include(b => b.BorrowDetails)
                .ThenInclude(d => d.Book)
                    .ThenInclude(bk => bk.Publisher)
            .Include(b => b.BorrowDetails)
                .ThenInclude(d => d.Book)
                    .ThenInclude(bk => bk.Shelf)
            .FirstOrDefaultAsync(b => b.BorrowID == id);

        if (borrow == null)
            return NotFound();

        // Nếu người xem là Reader, chỉ được xem phiếu của mình
        if (User.IsInRole("Reader"))
        {
            int? readerId = int.Parse(User.FindFirst("ReaderID")?.Value);
            if (readerId == null || borrow.ReaderID != readerId)
                return Forbid();
        }

        return View(borrow);
    }
}
