using System;
using System.ComponentModel.DataAnnotations;

namespace _87242020355_TranNgocVanNghi.Models
{
    public class ShippingDetail
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ và tên người nhận.")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "Họ tên phải từ 2 đến 120 ký tự.")]
        [Display(Name = "Họ và tên")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ giao hàng.")]
        [StringLength(300, MinimumLength = 5, ErrorMessage = "Địa chỉ phải từ 5 đến 300 ký tự.")]
        [Display(Name = "Địa chỉ giao hàng")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ email.")]
        [EmailAddress(ErrorMessage = "Địa chỉ email không đúng định dạng.")]
        [Display(Name = "Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        [StringLength(20, ErrorMessage = "Số điện thoại tối đa 20 ký tự.")]
        [Display(Name = "Số điện thoại")]
        public string Mobile { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn ngày nhận hàng mong muốn.")]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày giao dự kiến")]
        public DateTime ReleaseDate { get; set; } = DateTime.Today.AddDays(3);
    }
}
