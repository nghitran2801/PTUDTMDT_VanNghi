using System.ComponentModel.DataAnnotations;
using System.Linq;
using _87242020355_TranNgocVanNghi.Data;

namespace _87242020355_TranNgocVanNghi.Validation
{
    public class GenreAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
            {
                return new ValidationResult("Vui lòng chọn thể loại hợp lệ.");
            }

            if (!int.TryParse(value.ToString(), out int genreId) || genreId <= 0)
            {
                return new ValidationResult("Mã thể loại phải là số nguyên dương hợp lệ.");
            }

            var context = validationContext.GetService(typeof(ApplicationDbContext)) as ApplicationDbContext;
            if (context == null)
            {
                return ValidationResult.Success;
            }

            bool exists = context.Genres.Any(g => g.ID == genreId);
            if (!exists)
            {
                return new ValidationResult("Thể loại được chọn không tồn tại trong cơ sở dữ liệu.");
            }

            return ValidationResult.Success;
        }
    }
}
