using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LibraryManagement.Controllers
{
    public class ReaderHomeController : Controller
    {
        private readonly LibraryContext _context;
        private readonly IWebHostEnvironment _env;

        public ReaderHomeController(LibraryContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public IActionResult Index()
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role != "Reader") return RedirectToAction("Login", "Account");

            ViewBag.Username = User.FindFirst(ClaimTypes.Name)?.Value;
            return RedirectToAction("Index","Home");
        }

        public async Task<IActionResult> Profile()
        {
            int? id = int.Parse(User.FindFirst("UserId")?.Value);
            if (id == null) return RedirectToAction("Login", "Account");

            var acc = await _context.Accounts.FindAsync(id);
            var reader = await _context.Readers.FirstOrDefaultAsync(r => r.AccountID == acc.AccountID);
            return View(reader);
        }

        [HttpPost]
        public async Task<IActionResult> Profile(Reader model, IFormFile? avatarFile)
        {
            int? id = int.Parse(User.FindFirst("ReaderID")?.Value);
            if (id == null) return RedirectToAction("Login", "Account");

            var reader = await _context.Readers.FirstOrDefaultAsync(r => r.ReaderID == model.ReaderID);
            if (reader == null) return RedirectToAction("Login", "Account");

            reader.FullName = model.FullName;
            reader.Email = model.Email;
            reader.Phone = model.Phone;
            reader.Address = model.Address;

            // Upload ảnh đại diện
            if (avatarFile != null && avatarFile.Length > 0)
            {
                string folder = Path.Combine(_env.WebRootPath, "uploads/avatars");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                //  Xóa ảnh cũ nếu có
                if (!string.IsNullOrEmpty(reader.Avatar) && reader.Avatar != "/uploads/avatars/default-avatar.png")
                {
                    string oldPath = Path.Combine(_env.WebRootPath, reader.Avatar.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                string fileName = $"{Path.GetFileName(avatarFile.FileName)}";
                string filePath = Path.Combine(folder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await avatarFile.CopyToAsync(stream);
                }
                reader.Avatar = "/uploads/avatars/" + fileName;
            }

            await _context.SaveChangesAsync();
            ViewBag.Success = "Cập nhật thành công!";
            return View(reader);
        }
    }
}
