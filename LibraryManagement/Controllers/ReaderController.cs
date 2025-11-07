using LibraryManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Admin")]
public class ReaderController : Controller
{
    private readonly LibraryContext _context;

    public ReaderController(LibraryContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var readers = await _context.Readers
            .Include(r => r.Account)
            .OrderBy(r => r.FullName)
            .ToListAsync();

        return View(readers);
    }

    [HttpPost]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var reader = await _context.Readers
            .Include(r => r.Account)
            .FirstOrDefaultAsync(r => r.ReaderID == id);

        if (reader == null)
            return Json(new { success = false, message = "Không tìm thấy độc giả" });

        reader.Account.IsActive = !reader.Account.IsActive;
        await _context.SaveChangesAsync();

        return Json(new
        {
            success = true,
            status = reader.Account.IsActive ? "Đang hoạt động" : "Vô hiệu hóa"
        });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var reader = await _context.Readers
            .Include(r => r.Borrows)
            .Include(r => r.Account)
            .FirstOrDefaultAsync(r => r.ReaderID == id);

        if (reader == null)
            return Json(new { success = false, message = "Không tìm thấy độc giả" });
        //  Kiểm tra độc giả đang mượn sách
        bool hasActiveBorrow = await _context.Borrows
            .AnyAsync(b => b.ReaderID == id && b.Status != "Đã trả");

        if (hasActiveBorrow)
        {
            return Json(new {sucess = false, message = "Không thể xóa độc giả vì còn phiếu mượn chưa trả!"});
        }

        //  Kiểm tra độc giả đang vi phạm
        bool hasActiveViolationn = await _context.Violations
            .AnyAsync(v => v.ReaderID == id && v.Status != "Đã xử lý");

        if (hasActiveViolationn)
        {
            return Json(new { sucess = false, message = "Không thể xóa độc giả vì còn vi phạm chưa xử lý!" });
        }

        _context.Accounts.Remove(reader.Account);
        _context.Readers.Remove(reader);
        await _context.SaveChangesAsync();

        return Json(new { success = true });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> GetReaders(string? search, int page = 1, int pageSize = 10)
    {
        var query = _context.Readers
            .Include(r => r.Account)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            search = search.ToLower();
            query = query.Where(r =>
                r.FullName.ToLower().Contains(search) ||
                r.Email.ToLower().Contains(search) ||
                r.Account.Username.ToLower().Contains(search));
        }

        int total = await query.CountAsync();
        var readers = await query
            .OrderBy(r => r.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new
            {
                r.ReaderID,
                r.FullName,
                r.Email,
                r.Phone,
                r.Avatar,
                Username = r.Account.Username,
                IsActive = r.Account.IsActive
            })
            .ToListAsync();

        return Json(new
        {
            data = readers,
            total,
            page,
            totalPages = (int)Math.Ceiling(total / (double)pageSize)
        });
    }
}
