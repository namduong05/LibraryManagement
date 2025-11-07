using Microsoft.AspNetCore.Mvc;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;

namespace LibraryManagement.Controllers
{
    public class BorrowRequestController : Controller
    {
        private readonly LibraryContext _context;

        public BorrowRequestController(LibraryContext context)
        {
            _context = context;
        }
        [Authorize(Roles = "Admin")]

        public async Task<IActionResult> Index()
        {
            var requests = await _context.BorrowRequests
                .Include(r => r.Reader)
                .Include(r => r.BorrowRequestDetails)
                .ThenInclude(d => d.Book)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();
            return View(requests);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Approve(int id)
        {
            var request = await _context.BorrowRequests
                .Include(r => r.BorrowRequestDetails)
                .FirstOrDefaultAsync(r => r.RequestID == id);
            if (request == null) return NotFound();
            // Tạo phiếu muọn
            var borrow = new Borrow
            {
                ReaderID = request.ReaderID,
                BorrowDate = DateTime.Now,
                ReturnDate = DateTime.Now.AddDays(7),
                Status = "Đang mượn"
            };
            _context.Borrows.Add(borrow);
            await _context.SaveChangesAsync();
            foreach (var d in request.BorrowRequestDetails)
            {
                var book = await _context.Books.FindAsync(d.BookID);
                if (book.Quantity <= 0)
                    return Json(new { success = false, message = $"Sách '{book.Title}' đã hết!" });

                _context.BorrowDetails.Add(new BorrowDetail
                {
                    BorrowID = borrow.BorrowID,
                    BookID = d.BookID,
                    Quantity = 1
                });

                book.Quantity -= 1; // giảm số lượng trong kho
            }
            request.Status = "Approve";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Reject(int id)
        {
            var request = await _context.BorrowRequests.FindAsync(id);
            if(request == null) return NotFound();
            request.Status = "Reject";
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Reader")]
        public async Task<IActionResult> ReaderIndex()
        {
            var readerId = int.Parse(User.FindFirst("ReaderID")?.Value);
            if (readerId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var requests = await _context.BorrowRequests
                .Include(r => r.BorrowRequestDetails)
                .ThenInclude(d => d.Book)
                .Where(r => r.ReaderID == readerId)
                .OrderByDescending(r => r.RequestDate)
                .ToListAsync();

            return View(requests);
        }

    }
}
