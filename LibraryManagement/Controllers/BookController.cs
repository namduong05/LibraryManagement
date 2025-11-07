using LibraryManagement.Data;
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
namespace LibraryManagement.Controllers
{
    [Authorize]
    public class BookController : Controller
    {
        private readonly LibraryContext _context;
        private readonly IWebHostEnvironment _env;

        public BookController(LibraryContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        [AllowAnonymous]
        public IActionResult Index()
        {
            ViewBag.Role = User.FindFirst(ClaimTypes.Role)?.Value ?? "Guest";
            return View();
        }


        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Publishers = new SelectList(_context.Publishers.ToList(), "PublisherID", "PublisherName");
            ViewBag.Shelves = new SelectList(_context.Shelves.ToList(), "ShelfID", "ShelfName");
            ViewBag.Categories = new MultiSelectList(_context.Categories.ToList(), "CategoryID", "CategoryName");
            ViewBag.Authors = new MultiSelectList(_context.Authors.ToList(), "AuthorID", "AuthorName");

            return View();
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([FromForm] Book model, [FromForm] int[] selectedCategories, [FromForm] int[] selectedAuthors, [FromForm] IFormFile? coverImage)
        {
            //  Upload ảnh bìa nếu có
            if (coverImage != null && coverImage.Length > 0)
            {
                var fileName = Path.GetFileNameWithoutExtension(coverImage.FileName);
                var extension = Path.GetExtension(coverImage.FileName);
                var newFile = $"{fileName}{extension}";
                var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/books", newFile);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await coverImage.CopyToAsync(stream);
                }

                model.CoverImage = "/uploads/books/" + newFile;
            }

            _context.Books.Add(model);
            await _context.SaveChangesAsync();

            //  Thêm thể loại
            if (selectedCategories != null)
            {
                foreach (var categoryId in selectedCategories)
                {
                    _context.Book_Categories.Add(new Book_Category
                    {
                        BookID = model.BookID,
                        CategoryID = categoryId
                    });
                }
            }

            //  Thêm tác giả
            if (selectedAuthors != null)
            {
                foreach (var authorId in selectedAuthors)
                {
                    _context.Book_Authors.Add(new Book_Author
                    {
                        BookID = model.BookID,
                        AuthorID = authorId
                    });
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
            
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _context.Books
                .Include(b => b.Book_Categories)
                .Include(b => b.Book_Authors)
                .FirstOrDefaultAsync(b => b.BookID == id);
            if (book == null) return NotFound();

            // Dropdowns cho NXB, Kệ
            ViewBag.Publishers = new SelectList(_context.Publishers, "PublisherID", "PublisherName", book.PublisherID);
            ViewBag.Shelves = new SelectList(_context.Shelves, "ShelfID", "ShelfName", book.ShelfID);

            // Thể loại
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.SelectedCategories = book?.Book_Categories?.Select(bc => bc.CategoryID).ToList();

            // Tac giả
            ViewBag.Authors = _context.Authors.ToList();
            ViewBag.SelectedAuthors = book?.Book_Authors?.Select(ba => ba.AuthorID).ToList();

            return View(book);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Edit(Book model, List<int> selectedCategories, [FromForm] int[] selectedAuthors, IFormFile? coverFile)
        {
            var book = await _context.Books
                .Include(b => b.Book_Categories)
                .Include(b => b.Book_Authors)
                .FirstOrDefaultAsync(b => b.BookID == model.BookID);

            if (book == null) return NotFound();

            // Cập nhật thông tin cơ bản
            book.Title = model.Title;
            book.PublishYear = model.PublishYear;
            book.Quantity = model.Quantity;
            book.PublisherID = model.PublisherID;
            book.ShelfID = model.ShelfID;

            //  Xử lý upload ảnh mới
            if (coverFile != null && coverFile.Length > 0)
            {
                // Xóa ảnh cũ
                if (!string.IsNullOrEmpty(book.CoverImage))
                {
                    string oldPath = Path.Combine(_env.WebRootPath, book.CoverImage.TrimStart('/'));
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }

                string folder = Path.Combine(_env.WebRootPath, "uploads/books");
                if (!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = $"{Path.GetFileName(coverFile.FileName)}";
                string path = Path.Combine(folder, fileName);
                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await coverFile.CopyToAsync(stream);
                }
                book.CoverImage = "/uploads/books/" + fileName;
            }

            //  Cập nhật thể loại (bảng trung gian)
            var existingC = book.Book_Categories.ToList();

            // Xóa những thể loại không còn chọn
            foreach (var old in existingC)
            {
                if (!selectedCategories.Contains(old.CategoryID))
                    _context.Book_Categories.Remove(old);
            }

            // Thêm những thể loại mới chọn
            foreach (var catId in selectedCategories)
            {
                if (!existingC.Any(bc => bc.CategoryID == catId))
                {
                    _context.Book_Categories.Add(new Book_Category
                    {
                        BookID = book.BookID,
                        CategoryID = catId
                    });
                }
            }

            //  Cập nhật tác giả (bảng trung gian)
            var existingA = book.Book_Authors.ToList();

            // Xóa những tác giả không còn chọn
            foreach (var old in existingA)
            {
                if (!selectedAuthors.Contains(old.AuthorID))
                    _context.Book_Authors.Remove(old);
            }

            // Thêm những tác giả mới chọn
            foreach (var autId in selectedAuthors)
            {
                if (!existingA.Any(bc => bc.AuthorID == autId))
                {
                    _context.Book_Authors.Add(new Book_Author
                    {
                        BookID = book.BookID,
                        AuthorID = autId
                    });
                }
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Thao tác thành công!";
            return RedirectToAction("Index");
        }
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books.Include(b => b.Shelf).Include(b => b.Publisher).FirstOrDefaultAsync(b => b.BookID == id);
            if (book == null) return NotFound();
            return View(book);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books
                   .Include(b => b.BorrowDetails)
                   .FirstOrDefaultAsync(b => b.BookID == id);

            if (book == null)
                return NotFound();

            //  Kiểm tra sách đang được mượn
            bool isBeingBorrowed = await _context.BorrowDetails
                .AnyAsync(bd => bd.BookID == id && bd.Borrow.Status != "Đã trả");

            if (isBeingBorrowed)
            {
                TempData["ErrorMessage"] = "Thao tác thất bại";
                return RedirectToAction(nameof(Index));
            }

            if (!string.IsNullOrEmpty(book.CoverImage))
            {
                string oldPath = Path.Combine(_env.WebRootPath, book.CoverImage.TrimStart('/'));
                if (System.IO.File.Exists(oldPath))
                    System.IO.File.Delete(oldPath);
            }

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Thao tác thành công";
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var book = await _context.Books
                .Include(b => b.Publisher)
                .Include(b => b.Shelf)
                .Include(b => b.Book_Authors).ThenInclude(ba => ba.Author)
                .Include(b => b.Book_Categories).ThenInclude(bc => bc.Category)
                .FirstOrDefaultAsync(b => b.BookID == id);

            if (book == null)
                return NotFound();

            return View(book);
        }

        [Authorize(Roles = "Reader")]
        [HttpPost]
        public async Task<IActionResult> RequestBorrow([FromBody] List<int> bookIds)
        {
            var readerId = int.Parse(User.FindFirst("ReaderID")?.Value);
            if (readerId == null) return Json(new { success = false, message = "Vui lòng đăng nhập lại!" });
            if (bookIds == null || !bookIds.Any()) return Json(new { success = false, message = "Bạn chưa chọn sách nào!" });
            var request = new BorrowRequest
            {
                ReaderID = readerId,
                Status = "Pending",
                RequestDate = DateTime.Now
            };
            _context.BorrowRequests.Add(request);
            await _context.SaveChangesAsync();
            foreach (var bookId in bookIds)
            {
                _context.BorrowRequestDetails.Add(
                        new BorrowRequestDetail
                        {
                            RequestID = request.RequestID,
                            BookID = bookId
                        }
                    );
            }

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Đã gửi yêu cầu mượn sách thành công!" });
        }
    }
}
