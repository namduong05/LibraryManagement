using LibraryManagement.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LibraryManagement.Controllers
{
    public class HomeController : Controller
    {
        private readonly LibraryContext _context;

        public HomeController(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if(User.FindFirst(ClaimTypes.Role)?.Value == "Admin")
            {
                return RedirectToAction("Index", "AdminHome");
            }
            // Lấy 8 sách mới nhất
            var books = await _context.Books
                .Include(b => b.Publisher)
                .OrderByDescending(b => b.BookID)
                .Take(8)
                .ToListAsync();

            return View(books);
        }
    }
}
