using LibraryManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers.API
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowApiController : Controller
    {
        private readonly LibraryContext _context;

        public BorrowApiController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetBorrows(string? search, int page = 1, int pageSize = 10)
        {
            var query = _context.Borrows
                .Include(b => b.Reader)
                .Include(b => b.BorrowDetails)
                    .ThenInclude(d => d.Book)
                .AsQueryable();

            // filter theo tên độc giả hoặc mã phiếu
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(b =>
                    b.Reader.FullName.Contains(search) ||
                    b.BorrowID.ToString().Contains(search));
            }

            // cập nhật trạng thái quá hạn tạm thời
            var today = DateTime.Today;
            var borrows = await query
                .OrderByDescending(b => b.BorrowDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(b => new
                {
                    b.BorrowID,
                    Reader = b.Reader.FullName,
                    b.BorrowDate,
                    b.ReturnDate,
                    b.Status,
                    IsOverdue = (b.Status == "Đang mượn" && b.ReturnDate < today)
                })
                .ToListAsync();

            int total = await query.CountAsync();
            return Ok(new
            {
                data = borrows,
                page,
                totalPages = (int)Math.Ceiling(total / (double)pageSize)
            });
        }

        [HttpPut("{id}/return")]
        public async Task<IActionResult> ReturnBorrow(int id)
        {
            var borrow = await _context.Borrows
                .Include(b => b.BorrowDetails)
                .FirstOrDefaultAsync(b => b.BorrowID == id);

            if (borrow == null) return NotFound("Không tìm thấy phiếu mượn.");

            if (borrow.Status == "Đã trả")
                return BadRequest("Phiếu này đã được trả rồi.");

            // Cập nhật trạng thái
            borrow.Status = "Đã trả";
            borrow.ActualReturnDate = DateTime.Now;

            //  Cộng lại số lượng sách
            foreach (var detail in borrow.BorrowDetails)
            {
                var book = await _context.Books.FindAsync(detail.BookID);
                if (book != null)
                {
                    book.Quantity += detail.Quantity;
                }
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = $"Phiếu mượn #{id} đã được trả thành công." });
        }
    }
}
