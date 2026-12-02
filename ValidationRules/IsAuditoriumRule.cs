using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace trpo_9_km.ValidationRules
{
    public class IsAuditoriumRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "")?.ToString()?.Trim();

            if (!int.TryParse(input, out int number))
            {
                return new ValidationResult(false, "Некорректный ввод");
            }

            if (number < 100 || number > 500)
            {
                return new ValidationResult(false, "Номер кабинета должен быть от 100 до 500");
            }

            return ValidationResult.ValidResult;
        }
    }
}
