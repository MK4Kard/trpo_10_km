using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace trpo_9_km.ValidationRules
{
    public class IsLessonRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "")?.ToString()?.Trim();

            if (!int.TryParse(input, out int number))
            {
                return new ValidationResult(false, "Некорректный ввод");
            }

            if (number < 1 || number > 5)
            {
                return new ValidationResult(false, "Номер урока должен быть от 1 до 5");
            }

            return ValidationResult.ValidResult;
        }
    }
}
