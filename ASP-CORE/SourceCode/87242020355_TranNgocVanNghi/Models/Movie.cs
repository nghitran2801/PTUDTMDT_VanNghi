using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using _87242020355_TranNgocVanNghi.Validation;

namespace _87242020355_TranNgocVanNghi.Models
{
    public class Movie
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên sản phẩm.")]
        [StringLength(150, MinimumLength = 2, ErrorMessage = "Tên sản phẩm phải từ 2 đến 150 ký tự.")]
        [Display(Name = "Tên sản phẩm")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày phát hành.")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày phát hành")]
        [CheckDateGreaterThanTodayAttribute]
        public DateTime ReleaseDate { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá bán.")]
        [Column(TypeName = "decimal(18,2)")]
        [Range(5000, 100000000, ErrorMessage = "Giá bán phải từ 5.000 VNĐ đến 100.000.000 VNĐ.")]
        [Display(Name = "Giá bán (VNĐ)")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập đánh giá từ 1 đến 5 sao.")]
        [Range(1, 5, ErrorMessage = "Đánh giá phải nằm trong khoảng từ 1 đến 5.")]
        [Display(Name = "Đánh giá")]
        public int Rating { get; set; }

        [StringLength(500, ErrorMessage = "Mô tả không vượt quá 500 ký tự.")]
        [Display(Name = "Mô tả ngắn")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thể loại.")]
        [Display(Name = "Thể loại")]
        [GenreAttribute]
        public int GenreID { get; set; }

        [ForeignKey("GenreID")]
        [Display(Name = "Thể loại")]
        public virtual Genre GenreObj { get; set; }

        [Display(Name = "Đường dẫn ảnh")]
        public string PicturePath { get; set; }

        [NotMapped]
        [Display(Name = "Hình ảnh sản phẩm")]
        public IFormFile PictureUpload { get; set; }
    }
}
