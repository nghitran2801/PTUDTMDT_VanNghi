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
            if (!context.Genres.Any())
            {
                var genres = new List<Genre>
                {
                    new Genre { Name = "Khoa học Viễn tưởng" },
                    new Genre { Name = "Hành động & Phiêu lưu" },
                    new Genre { Name = "Hoạt hình & Gia đình" },
                    new Genre { Name = "Tâm lý & Chính kịch" }
                };

                context.Genres.AddRange(genres);
                context.SaveChanges();
            }

            if (!context.Movies.Any())
            {
                var sciFi = context.Genres.First(g => g.Name == "Khoa học Viễn tưởng").ID;
                var action = context.Genres.First(g => g.Name == "Hành động & Phiêu lưu").ID;
                var animation = context.Genres.First(g => g.Name == "Hoạt hình & Gia đình").ID;
                var drama = context.Genres.First(g => g.Name == "Tâm lý & Chính kịch").ID;

                var movies = new List<Movie>
                {
                    new Movie
                    {
                        Title = "Sài Gòn Neon 2099 (4K Blu-ray Boxset)",
                        ReleaseDate = new DateTime(2027, 3, 15),
                        Price = 399000m,
                        Rating = 5,
                        Description = "Phiên bản Collector 4K Ultra HD kèm sách ảnh concept art và thẻ bản quyền số.",
                        GenreID = sciFi,
                        PicturePath = "/images/saigon-neon-2099.jpg"
                    },
                    new Movie
                    {
                        Title = "Hành Trình Vũ Trụ Xanh (IMAX Edition)",
                        ReleaseDate = new DateTime(2027, 5, 20),
                        Price = 450000m,
                        Rating = 5,
                        Description = "Bộ đĩa IMAX giới hạn với âm thanh Dolby Atmos và phụ đề đa ngôn ngữ.",
                        GenreID = sciFi,
                        PicturePath = "/images/hanh-trinh-vu-tru.jpg"
                    },
                    new Movie
                    {
                        Title = "Chiến Binh Biển Đông (Steelbook)",
                        ReleaseDate = new DateTime(2027, 4, 30),
                        Price = 320000m,
                        Rating = 4,
                        Description = "Hộp thiếc Steelbook cao cấp kèm 90 phút hậu trường sản xuất độc quyền.",
                        GenreID = action,
                        PicturePath = "/images/chien-binh-bien-dong.jpg"
                    },
                    new Movie
                    {
                        Title = "Vương Quốc Mây Trắng (Family Boxset)",
                        ReleaseDate = new DateTime(2027, 6, 1),
                        Price = 249000m,
                        Rating = 5,
                        Description = "Phim hoạt hình 3D dành cho gia đình tặng kèm đĩa CD nhạc phim OST.",
                        GenreID = animation,
                        PicturePath = "/images/vuong-quoc-may-trang.jpg"
                    },
                    new Movie
                    {
                        Title = "Những Mùa Hè Rực Rỡ (Special Edition)",
                        ReleaseDate = new DateTime(2027, 7, 10),
                        Price = 189000m,
                        Rating = 4,
                        Description = "Phiên bản đặc biệt gồm đĩa DVD gốc và mã xem trực tuyến 4K vĩnh viễn.",
                        GenreID = drama,
                        PicturePath = "/images/nhung-mua-he-ruc-ro.jpg"
                    },
                    new Movie
                    {
                        Title = "Mật Mã Thời Gian (Director's Cut)",
                        ReleaseDate = new DateTime(2027, 8, 25),
                        Price = 279000m,
                        Rating = 5,
                        Description = "Bản dựng đạo diễn dài 180 phút với cái kết mở rộng và bình luận âm thanh.",
                        GenreID = action,
                        PicturePath = "/images/mat-ma-thoi-gian.jpg"
                    }
                };

                context.Movies.AddRange(movies);
                context.SaveChanges();
            }
        }
    }
}
