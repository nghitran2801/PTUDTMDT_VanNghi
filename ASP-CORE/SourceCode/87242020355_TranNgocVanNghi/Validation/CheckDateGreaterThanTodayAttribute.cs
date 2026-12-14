using System;
using System.ComponentModel.DataAnnotations;

namespace _87242020355_TranNgocVanNghi.Validation
{
    public class CheckDateGreaterThanTodayAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
            {
                return ValidationResult.Success;
            }

            if (value is DateTime dateValue)
            {
                if (dateValue.Date >= DateTime.UtcNow.Date)
                {
                    return ValidationResult.Success;
                }

                return new ValidationResult(
                    ErrorMessage ?? "Ngày phát hành phải lớn hơn hoặc bằng ngày hiện tại (UTC)."
                );
            }

            return new ValidationResult("Định dạng ngày không hợp lệ.");
        }
    }
}
