using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _87242020355_TranNgocVanNghi.Models
{
    public class ChiTietHoaDon
    {
        [Key]
        public int MaChiTietHoaDon { get; set; }

        public int MaHoaDon { get; set; }

        [ForeignKey("MaHoaDon")]
        public virtual HoaDon HoaDonObj { get; set; }

        public int MaMovie { get; set; }

        [ForeignKey("MaMovie")]
        public virtual Movie MovieObj { get; set; }

        [Display(Name = "Số lượng")]
        public int SoLuong { get; set; }
    }
}
