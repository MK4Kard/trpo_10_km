using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace trpo_9_km.ValidationRules
{
    public class IsDateRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value is not DateOnly date)
            {
                return new ValidationResult(false, "Дата не указана");
            }

            if (date < new DateOnly(2025, 01, 01) || date > DateOnly.FromDateTime(DateTime.Now.AddDays(1)))
            {
                return new ValidationResult(false, "Некоректная дата");
            }

            return ValidationResult.ValidResult;
        }
    }
}
