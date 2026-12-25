using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _87242020355_TranNgocVanNghi.Data;
using _87242020355_TranNgocVanNghi.Extension;
using _87242020355_TranNgocVanNghi.Models;

namespace _87242020355_TranNgocVanNghi.Controllers
{
    public class MoviesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly EmailServiceNew _emailService;

        private static readonly string[] AllowedImageExtensions = new[]
        {
            ".jpg", ".jpeg", ".png", ".gif", ".webp"
        };

        public MoviesController(ApplicationDbContext context, IWebHostEnvironment env, EmailServiceNew emailService)
        {
            _context = context;
            _env = env;
            _emailService = emailService;
        }

        // GET: Movies
        public async Task<IActionResult> Index(int? genreId, string searchString)
        {
            var query = _context.Movies.Include(m => m.GenreObj).AsQueryable();

            if (genreId.HasValue && genreId.Value > 0)
            {
                query = query.Where(m => m.GenreID == genreId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                query = query.Where(m => m.Title.Contains(searchString) || m.Description.Contains(searchString));
            }

            ViewBag.Genres = new SelectList(await _context.Genres.OrderBy(g => g.Name).ToListAsync(), "ID", "Name", genreId);
            ViewBag.SelectedGenreId = genreId;
            ViewBag.SearchString = searchString;

            return View(await query.OrderByDescending(m => m.ID).ToListAsync());
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name");
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID,Title,ReleaseDate,Price,Rating,Description,GenreID,PicturePath,PictureUpload")] Movie movie)
        {
            if (movie.PictureUpload != null && movie.PictureUpload.Length > 0)
            {
                var ext = Path.GetExtension(movie.PictureUpload.FileName)?.ToLowerInvariant();
                if (string.IsNullOrEmpty(ext) || !AllowedImageExtensions.Contains(ext))
                {
                    ModelState.AddModelError("PictureUpload", "Chỉ chấp nhận tệp hình ảnh có đuôi .jpg, .jpeg, .png, .gif hoặc .webp.");
                }
            }

            if (ModelState.IsValid)
            {
                if (movie.PictureUpload != null && movie.PictureUpload.Length > 0)
                {
                    movie.PicturePath = await SaveImageAsync(movie.PictureUpload);
                }
                else
                {
                    movie.PicturePath = "/images/no-image.jpg";
                }

                _context.Add(movie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID,Title,ReleaseDate,Price,Rating,Description,GenreID,PicturePath,PictureUpload")] Movie movie)
        {
            if (id != movie.ID)
            {
                return NotFound();
            }

            if (movie.PictureUpload != null && movie.PictureUpload.Length > 0)
            {
                var ext = Path.GetExtension(movie.PictureUpload.FileName)?.ToLowerInvariant();
                if (string.IsNullOrEmpty(ext) || !AllowedImageExtensions.Contains(ext))
                {
                    ModelState.AddModelError("PictureUpload", "Chỉ chấp nhận tệp hình ảnh có đuôi .jpg, .jpeg, .png, .gif hoặc .webp.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (movie.PictureUpload != null && movie.PictureUpload.Length > 0)
                    {
                        movie.PicturePath = await SaveImageAsync(movie.PictureUpload);
                    }
                    else if (string.IsNullOrWhiteSpace(movie.PicturePath))
                    {
                        movie.PicturePath = "/images/no-image.jpg";
                    }

                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovieExists(movie.ID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["GenreID"] = new SelectList(_context.Genres, "ID", "Name", movie.GenreID);
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Movies/Cart
        public IActionResult Cart()
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon") ?? new HoaDon
            {
                NgayLap = DateTime.Now,
                ChiTietHoaDons = new System.Collections.Generic.List<ChiTietHoaDon>()
            };
            return View("AddToCart", hoaDon);
        }

        // GET: Movies/AddToCart/5
        public async Task<IActionResult> AddToCart(int id)
        {
            var movie = await _context.Movies
                .Include(m => m.GenreObj)
                .FirstOrDefaultAsync(m => m.ID == id);

            if (movie == null)
            {
                return NotFound();
            }

            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon") ?? new HoaDon
            {
                NgayLap = DateTime.Now,
                ChiTietHoaDons = new System.Collections.Generic.List<ChiTietHoaDon>()
            };

            if (hoaDon.ChiTietHoaDons == null)
            {
                hoaDon.ChiTietHoaDons = new System.Collections.Generic.List<ChiTietHoaDon>();
            }

            var existingItem = hoaDon.ChiTietHoaDons.FirstOrDefault(ct => ct.MaMovie == id);
            if (existingItem != null)
            {
                existingItem.SoLuong += 1;
            }
            else
            {
                hoaDon.ChiTietHoaDons.Add(new ChiTietHoaDon
                {
                    MaMovie = movie.ID,
                    MovieObj = movie,
                    SoLuong = 1
                });
            }

            hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(ct => ct.SoLuong * (ct.MovieObj?.Price ?? 0));
            HttpContext.Session.Set("HoaDon", hoaDon);

            return View("AddToCart", hoaDon);
        }

        // GET: Movies/RemoveFromCart?maMovies=5
        public IActionResult RemoveFromCart(int maMovies)
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            if (hoaDon != null && hoaDon.ChiTietHoaDons != null)
            {
                var item = hoaDon.ChiTietHoaDons.FirstOrDefault(ct => ct.MaMovie == maMovies);
                if (item != null)
                {
                    hoaDon.ChiTietHoaDons.Remove(item);
                }

                hoaDon.TongTien = hoaDon.ChiTietHoaDons.Sum(ct => ct.SoLuong * (ct.MovieObj?.Price ?? 0));
                HttpContext.Session.Set("HoaDon", hoaDon);
            }
            else
            {
                hoaDon = new HoaDon
                {
                    NgayLap = DateTime.Now,
                    ChiTietHoaDons = new System.Collections.Generic.List<ChiTietHoaDon>()
                };
            }

            return View("AddToCart", hoaDon);
        }

        // GET: Movies/Checkout
        public IActionResult Checkout()
        {
            var hoaDon = HttpContext.Session.Get<HoaDon>("HoaDon");
            if (hoaDon == null || hoaDon.ChiTietHoaDons == null || !hoaDon.ChiTietHoaDons.Any())
            {
                TempData["Message"] = "Giỏ hàng của bạn đang trống. Vui lòng chọn sản phẩm trước khi thanh toán.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.HoaDon = hoaDon;
            var model = new ShippingDetail
            {
                Email = User.Identity?.IsAuthenticated == true ? User.Identity.Name : string.Empty,
                ReleaseDate = DateTime.Today.AddDays(3)
            };
            return View(model);
        }

        // POST: Movies/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout([Bind("ID,Name,Address,Email,Mobile,ReleaseDate")] ShippingDetail detail)
        {
            var cart = HttpContext.Session.Get<HoaDon>("HoaDon");
            if (cart == null || cart.ChiTietHoaDons == null || !cart.ChiTietHoaDons.Any())
            {
                TempData["Message"] = "Giỏ hàng của bạn đang trống. Vui lòng chọn sản phẩm trước khi thanh toán.";
                return RedirectToAction(nameof(Index));
            }

            if (!ModelState.IsValid)
            {
                ViewBag.HoaDon = cart;
                return View(detail);
            }

            // 1. Lưu HoaDon + ChiTietHoaDon + ShippingDetail vào CSDL trước
            var hoaDonDb = new HoaDon
            {
                NgayLap = DateTime.Now,
                MaKhachHang = User.Identity?.IsAuthenticated == true ? User.Identity.Name : detail.Email,
                TongTien = cart.ChiTietHoaDons.Sum(ct => ct.SoLuong * (ct.MovieObj?.Price ?? 0)),
                ChiTietHoaDons = new List<ChiTietHoaDon>()
            };

            foreach (var item in cart.ChiTietHoaDons)
            {
                hoaDonDb.ChiTietHoaDons.Add(new ChiTietHoaDon
                {
                    MaMovie = item.MaMovie,
                    SoLuong = item.SoLuong
                });
            }

            _context.HoaDons.Add(hoaDonDb);
            _context.ShippingDetails.Add(detail);
            await _context.SaveChangesAsync();

            // 2. Tạo nội dung email HTML (có HtmlEncode chống HTML injection) và gửi xác nhận
            var sb = new StringBuilder();
            sb.Append("<h2>Xác nhận đơn hàng #" + hoaDonDb.MaHoaDon + " - Trần Ngọc Vân Nghi 87242020355</h2>");
            sb.Append("<p>Xin chào <strong>" + WebUtility.HtmlEncode(detail.Name) + "</strong>,</p>");
            sb.Append("<p>Cảm ơn bạn đã đặt hàng. Thông tin giao hàng của bạn:</p>");
            sb.Append("<ul>");
            sb.Append("<li><strong>Địa chỉ:</strong> " + WebUtility.HtmlEncode(detail.Address) + "</li>");
            sb.Append("<li><strong>Số điện thoại:</strong> " + WebUtility.HtmlEncode(detail.Mobile) + "</li>");
            sb.Append("<li><strong>Email:</strong> " + WebUtility.HtmlEncode(detail.Email) + "</li>");
            sb.Append("<li><strong>Ngày giao dự kiến:</strong> " + detail.ReleaseDate.ToString("dd/MM/yyyy") + "</li>");
            sb.Append("</ul>");
            sb.Append("<table border='1' cellpadding='8' cellspacing='0' style='border-collapse:collapse;width:100%;'>");
            sb.Append("<thead><tr><th>Sản phẩm</th><th>Số lượng</th><th>Đơn giá</th><th>Thành tiền</th></tr></thead><tbody>");
            foreach (var item in cart.ChiTietHoaDons)
            {
                var title = WebUtility.HtmlEncode(item.MovieObj?.Title ?? $"Mã SP #{item.MaMovie}");
                var price = item.MovieObj?.Price ?? 0;
                var lineTotal = price * item.SoLuong;
                sb.Append($"<tr><td>{title}</td><td align='center'>{item.SoLuong}</td><td align='right'>{price:N0} VNĐ</td><td align='right'>{lineTotal:N0} VNĐ</td></tr>");
            }
            sb.Append($"</tbody><tfoot><tr><td colspan='3' align='right'><strong>Tổng cộng:</strong></td><td align='right'><strong>{hoaDonDb.TongTien:N0} VNĐ</strong></td></tr></tfoot>");
            sb.Append("</table>");
            sb.Append("<p style='margin-top:16px;color:#555;'>Trân trọng,<br/>Trần Ngọc Vân Nghi 87242020355</p>");

            var (emailSent, emailMsg) = await _emailService.SendEmailAsync(
                detail.Email,
                $"Xác nhận đơn hàng #{hoaDonDb.MaHoaDon} - Trần Ngọc Vân Nghi 87242020355",
                sb.ToString());

            // 3. Xóa giỏ hàng khỏi Session
            HttpContext.Session.Remove("HoaDon");

            ViewBag.MaHoaDon = hoaDonDb.MaHoaDon;
            ViewBag.TongTien = hoaDonDb.TongTien;
            ViewBag.EmailSent = emailSent;
            ViewBag.EmailMessage = emailMsg;

            return View("CheckoutCompleted", detail);
        }

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return "/images/no-image.jpg";
            }

            var extension = Path.GetExtension(file.FileName)?.ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !AllowedImageExtensions.Contains(extension))
            {
                throw new InvalidOperationException("Định dạng ảnh không được hỗ trợ.");
            }

            var imagesFolder = Path.Combine(_env.WebRootPath, "images");
            if (!Directory.Exists(imagesFolder))
            {
                Directory.CreateDirectory(imagesFolder);
            }

            var fileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(imagesFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/images/{fileName}";
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.ID == id);
        }
    }
}
