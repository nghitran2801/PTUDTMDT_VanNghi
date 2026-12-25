using System;
using System.Collections.Generic;
using System.Linq;
using _87242020355_TranNgocVanNghi.Models;

namespace _87242020355_TranNgocVanNghi.Data
{
    public static class DbInitializer
    {
        public static void Seed(ApplicationDbContext context)
        {
            // Chuẩn hóa tên 3 thể loại chính theo yêu cầu (nếu đã có tên cũ thì cập nhật)
            var renameMap = new Dictionary<string, string>
            {
                { "Tâm lý & Chính kịch", "Chính kịch" },
                { "Hành động & Phiêu lưu", "Phiêu lưu" },
                { "Khoa học Viễn tưởng", "Khoa học viễn tưởng" }
            };

            bool renamed = false;
            foreach (var pair in renameMap)
            {
                var existing = context.Genres.FirstOrDefault(g => g.Name == pair.Key);
                if (existing != null && !context.Genres.Any(g => g.Name == pair.Value))
                {
                    existing.Name = pair.Value;
                    renamed = true;
                }
            }
            if (renamed)
            {
                context.SaveChanges();
            }

            var requiredGenres = new[]
            {
                "Chính kịch",
                "Phiêu lưu",
                "Khoa học viễn tưởng",
                "Hoạt hình & Gia đình"
            };

            bool addedGenres = false;
            foreach (var name in requiredGenres)
            {
                if (!context.Genres.Any(g => g.Name == name))
                {
                    context.Genres.Add(new Genre { Name = name });
                    addedGenres = true;
                }
            }
            if (addedGenres)
            {
                context.SaveChanges();
            }

            var dramaId = context.Genres.First(g => g.Name == "Chính kịch").ID;
            var adventureId = context.Genres.First(g => g.Name == "Phiêu lưu").ID;
            var sciFiId = context.Genres.First(g => g.Name == "Khoa học viễn tưởng").ID;
            var animationId = context.Genres.First(g => g.Name == "Hoạt hình & Gia đình").ID;

            var seedMovies = new List<Movie>
            {
                new Movie
                {
                    Title = "Sài Gòn Neon 2099 (4K Blu-ray Boxset)",
                    ReleaseDate = new DateTime(2027, 3, 15),
                    Price = 399000m,
                    Rating = 5,
                    Description = "Phiên bản Collector 4K Ultra HD kèm sách ảnh concept art và thẻ bản quyền số.",
                    GenreID = sciFiId,
                    PicturePath = "/images/saigon-neon-2099.jpg"
                },
                new Movie
                {
                    Title = "Hành Trình Vũ Trụ Xanh (IMAX Edition)",
                    ReleaseDate = new DateTime(2027, 5, 20),
                    Price = 450000m,
                    Rating = 5,
                    Description = "Bộ đĩa IMAX giới hạn với âm thanh Dolby Atmos và phụ đề đa ngôn ngữ.",
                    GenreID = sciFiId,
                    PicturePath = "/images/hanh-trinh-vu-tru.jpg"
                },
                new Movie
                {
                    Title = "Chiến Binh Biển Đông (Steelbook)",
                    ReleaseDate = new DateTime(2027, 4, 30),
                    Price = 320000m,
                    Rating = 4,
                    Description = "Hộp thiếc Steelbook cao cấp kèm 90 phút hậu trường sản xuất độc quyền.",
                    GenreID = adventureId,
                    PicturePath = "/images/chien-binh-bien-dong.jpg"
                },
                new Movie
                {
                    Title = "Vương Quốc Mây Trắng (Family Boxset)",
                    ReleaseDate = new DateTime(2027, 6, 1),
                    Price = 249000m,
                    Rating = 5,
                    Description = "Phim hoạt hình 3D dành cho gia đình tặng kèm đĩa CD nhạc phim OST.",
                    GenreID = animationId,
                    PicturePath = "/images/vuong-quoc-may-trang.jpg"
                },
                new Movie
                {
                    Title = "Những Mùa Hè Rực Rỡ (Special Edition)",
                    ReleaseDate = new DateTime(2027, 7, 10),
                    Price = 189000m,
                    Rating = 4,
                    Description = "Phiên bản đặc biệt gồm đĩa DVD gốc và mã xem trực tuyến 4K vĩnh viễn.",
                    GenreID = dramaId,
                    PicturePath = "/images/nhung-mua-he-ruc-ro.jpg"
                },
                new Movie
                {
                    Title = "Mật Mã Thời Gian (Director's Cut)",
                    ReleaseDate = new DateTime(2027, 8, 25),
                    Price = 279000m,
                    Rating = 5,
                    Description = "Bản dựng đạo diễn dài 180 phút với cái kết mở rộng và bình luận âm thanh.",
                    GenreID = adventureId,
                    PicturePath = "/images/mat-ma-thoi-gian.jpg"
                },
                // 3 bộ phim mới nổi bật: 1 Chính kịch, 1 Phiêu lưu, 1 Khoa học viễn tưởng
                new Movie
                {
                    Title = "Bến Sông Mùa Gió Chướng (Collector's Edition)",
                    ReleaseDate = new DateTime(2027, 4, 18),
                    Price = 215000m,
                    Rating = 5,
                    Description = "Bộ phim chính kịch sâu lắng về tình thân và những lựa chọn cuộc đời bên dòng sông miền Tây, kèm đĩa phụ lục phỏng vấn đạo diễn.",
                    GenreID = dramaId,
                    PicturePath = "/images/ben-song-mua-gio-chuong.jpg"
                },
                new Movie
                {
                    Title = "Kho Báu Đảo Sương Mù (4K Adventure Edition)",
                    ReleaseDate = new DateTime(2027, 6, 22),
                    Price = 345000m,
                    Rating = 5,
                    Description = "Hành trình thám hiểm đại dương và hòn đảo bí ẩn đầy kịch tính, phiên bản Blu-ray 4K kèm bản đồ kho báu in nổi.",
                    GenreID = adventureId,
                    PicturePath = "/images/kho-bau-dao-suong-mu.jpg"
                },
                new Movie
                {
                    Title = "Chân Trời Andromeda 2150 (Ultra HD Steelbook)",
                    ReleaseDate = new DateTime(2027, 9, 9),
                    Price = 420000m,
                    Rating = 5,
                    Description = "Siêu phẩm khoa học viễn tưởng về chuyến du hành liên ngân hà đến thiên hà Andromeda, âm thanh Dolby Atmos chuẩn rạp.",
                    GenreID = sciFiId,
                    PicturePath = "/images/chan-troi-andromeda-2150.jpg"
                }
            };

            bool addedMovies = false;
            foreach (var movie in seedMovies)
            {
                if (!context.Movies.Any(m => m.Title == movie.Title))
                {
                    context.Movies.Add(movie);
                    addedMovies = true;
                }
            }
            if (addedMovies)
            {
                context.SaveChanges();
            }
        }
    }
}
