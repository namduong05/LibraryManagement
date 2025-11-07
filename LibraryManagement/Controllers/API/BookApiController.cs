using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookApiController : Controller
    {
        private readonly LibraryContext _context;
        private readonly IWebHostEnvironment _env;

        public BookApiController(LibraryContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Search(string? keyword = "", int page = 1, int pageSize = 8)
        {
            var books = _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.Book_Categories)
                    .ThenInclude(bc => bc.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                keyword = keyword.ToLower();
                books = books.Where(b =>
                    b.Title.ToLower().Contains(keyword) ||
                    b.Publisher.PublisherName.ToLower().Contains(keyword) ||
                    b.Book_Categories.Any(c => c.Category.CategoryName.ToLower().Contains(keyword))
                );
            }

            var totalItems = books.Count();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var data = books
                .OrderByDescending(b => b.BookID)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new
                {
                    b.BookID,
                    b.Title,
                    b.CoverImage,
                    Publisher = b.Publisher.PublisherName,
                    Categories = b.Book_Categories.Select(c => c.Category.CategoryName),
                    b.PublishYear,
                    b.Quantity
                }).ToList();

            return Json(new { data, page, totalPages, totalItems });
        }
    } 
}
