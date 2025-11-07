using LibraryManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminHomeController : Controller
    {
        private readonly LibraryContext _context;

        public AdminHomeController(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            //  1. Thống kê tổng số
            var totalBooks = await _context.Books.CountAsync();
            var totalReaders = await _context.Readers.CountAsync();
            var totalBorrows = await _context.Borrows.CountAsync();
            var totalViolations = await _context.Violations.CountAsync();

            //  2. Sách mượn trong tháng
            var borrowInMonth = await _context.BorrowDetails
                .CountAsync();

            //  3. Số vi phạm chưa xử lý
            var unprocessedViolations = await _context.Violations
                .CountAsync(v => v.Status == "Chưa xử lý");

            //  4. Biểu đồ mượn theo tháng
            var monthlyData = await _context.Borrows
                .GroupBy(b => new { b.BorrowDate.Year, b.BorrowDate.Month })
                .Select(g => new
                {
                    Month = g.Key.Month,
                    Year = g.Key.Year,
                    Count = g.Count()
                })
                .OrderBy(g => g.Year).ThenBy(g => g.Month)
                .ToListAsync();

            ViewBag.TotalBooks = totalBooks;
            ViewBag.TotalReaders = totalReaders;
            ViewBag.TotalBorrows = totalBorrows;
            ViewBag.TotalViolations = totalViolations;
            ViewBag.BorrowInMonth = borrowInMonth;
            ViewBag.UnprocessedViolations = unprocessedViolations;

            ViewBag.MonthlyLabels = monthlyData.Select(m => $"{m.Month}/{m.Year}").ToList();
            ViewBag.MonthlyCounts = monthlyData.Select(m => m.Count).ToList();

            return View();
        }
    }
}
