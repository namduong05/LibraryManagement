using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace LibraryManagement.Controllers
{
    public class AccountController : Controller
    {
        private readonly LibraryContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AccountController(LibraryContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string username, string password, bool rememberMe)
        {
            // Mã hóa mật khẩu
            string hashedPassword = HashPassword(password);

            // Kiểm tra tài khoản trong DB
            var user = await _context.Accounts
                .Include(a => a.Reader)
                .FirstOrDefaultAsync(a => a.Username == username && a.PasswordHash == hashedPassword && a.IsActive);

            if (user == null)
            {
                ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu!";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("UserId", user.AccountID.ToString())
            };

            // Nếu là Reader, thêm ReaderID vào claim
            if (user.Role == "Reader")
            {
                claims.Add(new Claim("ReaderID", user.Reader.ReaderID.ToString()));
                claims.Add(new Claim("Avatar", user.Reader.Avatar ?? "/uploads/avatars/default-avatar.png"));
            }

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = rememberMe, // nếu true thì lưu cookie sau khi đóng trình duyệt
                ExpiresUtc = rememberMe ? DateTime.UtcNow.AddDays(7) : DateTime.UtcNow.AddHours(1)
            };

            var identity = new ClaimsIdentity(claims, "MyCookieAuth");
            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync("MyCookieAuth", principal, authProperties);

            

            // Chuyển hướng theo Role
            if (user.Role == "Admin")
                return RedirectToAction("Index", "AdminHome");
            else
                return RedirectToAction("Index", "Home");
        }

        [HttpGet]  
        public async Task<IActionResult> Logout()
        {
            //  1. Xóa cookie xác thực (SignOutAsync)
            await HttpContext.SignOutAsync("MyCookieAuth");

            //  2. Xóa toàn bộ session
            HttpContext.Session.Clear();

            //  3. Xóa cache trình duyệt
            Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
            Response.Headers["Pragma"] = "no-cache";
            Response.Headers["Expires"] = "0";

            return RedirectToAction("Login", "Account");
        }

        // Hàm mã hóa SHA256
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string username, string fullname, string email, string password, string confirmPassword)
        {
            if (password != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu nhập lại không khớp!";
                return View();
            }

            // Kiểm tra trùng tên đăng nhập
            if (await _context.Accounts.AnyAsync(a => a.Username == username))
            {
                ViewBag.Error = "Tên đăng nhập đã tồn tại!";
                return View();
            }

            // Tạo tài khoản mới
            string hash = HashPassword(password);
            var account = new Account
            {
                Username = username,
                PasswordHash = hash,
                Role = "Reader",
                IsActive = true
            };
            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            // Gắn với Reader
            var reader = new Reader
            {
                AccountID = account.AccountID,
                FullName = fullname,
                Email = email,
                Avatar = "/uploads/avatars/default-avatar.png"
            };
            _context.Readers.Add(reader);
            await _context.SaveChangesAsync();

            ViewBag.Success = "Đăng ký thành công! Hãy đăng nhập để tiếp tục.";
            return View();
        }

        public IActionResult ChangePassword()
        {
            if (int.Parse(User.FindFirst("UserId")?.Value) == null)
                return RedirectToAction("Login");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            int? id = int.Parse(_httpContextAccessor.HttpContext?.User.FindFirst("UserId")?.Value) - 1;
            if (id == null) return RedirectToAction("Login");

            var acc = await _context.Accounts.FindAsync(id+1);
            if (acc == null) return RedirectToAction("Login");

            string hashOld = HashPassword(oldPassword);
            if (acc.PasswordHash != hashOld)
            {
                ViewBag.Error = "Mật khẩu cũ không đúng!";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu mới nhập lại không khớp!";
                return View();
            }

            acc.PasswordHash = HashPassword(newPassword);
            await _context.SaveChangesAsync();

            ViewBag.Success = "Đổi mật khẩu thành công!";
            return View();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }

    }
}
