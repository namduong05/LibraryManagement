using LibraryManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class ViolationApiController : Controller
    {
        private readonly LibraryContext _context;

        public ViolationApiController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet("/api/ViolationApi")]
        public async Task<IActionResult> GetViolations(string? search, string? status, int page = 1, int pageSize = 10)
        {
            var query = _context.Violations
                .Include(v => v.Reader)
                .Include(v => v.ViolationDetails).ThenInclude(d => d.Book)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(v => v.Reader.FullName.Contains(search) || v.Note.Contains(search));
            }

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(v => v.Status == status);
            }

            var totalRecords = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

            var data = await query
                .OrderByDescending(v => v.ViolationDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(v => new
                {
                    v.ViolationID,
                    Reader = v.Reader.FullName,
                    v.ViolationDate,
                    v.TotalFine,
                    v.Status,
                    v.Note,
                    Details = v.ViolationDetails.Select(d => new
                    {
                        d.Book.Title,
                        d.Description,
                        d.FineAmount
                    })
                })
                .ToListAsync();

            return Json(new { data, page, totalPages, totalRecords });
        }

        [HttpPost("/api/ViolationApi/MarkAsResolved")]
        public async Task<IActionResult> MarkAsResolved(int id)
        {
            var v = await _context.Violations.FindAsync(id);
            if (v == null)
                return Json(new { success = false, message = "Không tìm thấy phiếu vi phạm." });

            v.Status = "Đã xử lý";
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("/api/ViolationApi/GetBorrowedBooks")]
        public async Task<IActionResult> GetBorrowedBooks(int readerId)
        {
            var books = await _context.BorrowDetails
                .Include(bd => bd.Book)
                .Where(bd => bd.Borrow.ReaderID == readerId)
                .Select(bd => new
                {
                    bd.Book.BookID,
                    bd.Book.Title
                })
                .Distinct()
                .ToListAsync();

            return Json(books);
        }
    }
}
