using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace trpo_9_km.ValidationRules
{
    public class IsTimeRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "")?.ToString()?.Trim();

            if (!TimeOnly.TryParse(input, out TimeOnly time))
            {
                return new ValidationResult(false, "Некорректный ввод");
            }

            if (time < new TimeOnly(8, 30) || time > new TimeOnly(17, 35))
            {
                return new ValidationResult(false, "Некоректное время");
            }

            return ValidationResult.ValidResult;
        }
    }
}
