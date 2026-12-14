using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace _87242020355_TranNgocVanNghi.Models
{
    public class Genre
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên thể loại.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Tên thể loại phải từ 2 đến 100 ký tự.")]
        [Display(Name = "Tên thể loại")]
        public string Name { get; set; }

        public virtual IList<Movie> Movies { get; set; } = new List<Movie>();
    }
}
