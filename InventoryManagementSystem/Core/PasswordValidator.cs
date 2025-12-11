using System.Text.RegularExpressions;

namespace InventoryManagementSystem.Core
{
    public static class PasswordValidator
    {
        public const int MinLength = 6;

        public const int MaxLength = 32;

        public const string AllowedSpecialChars = "!@#$%^&*()_+-=[]{}|;:,.<>?";

        public static ValidationResult Validate(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                return ValidationResult.Error("Пароль не может быть пустым");
            }

            if (password.Length < MinLength)
            {
                return ValidationResult.Error($"Пароль должен содержать минимум {MinLength} символов");
            }

            if (password.Length > MaxLength)
            {
                return ValidationResult.Error($"Пароль не должен превышать {MaxLength} символов");
            }

            if (password.Contains(' '))
            {
                return ValidationResult.Error("Пароль не должен содержать пробелы");
            }

            if (!Regex.IsMatch(password, @"[a-zA-Z]"))
            {
                return ValidationResult.Error("Пароль должен содержать хотя бы одну латинскую букву (a-z, A-Z)");
            }

            if (!Regex.IsMatch(password, @"\d"))
            {
                return ValidationResult.Error("Пароль должен содержать хотя бы одну цифру (0-9)");
            }

            if (Regex.IsMatch(password, @"[а-яА-ЯёЁ]"))
            {
                return ValidationResult.Error("Пароль не должен содержать русские буквы");
            }

            foreach (char c in password)
            {
                if (!char.IsLetterOrDigit(c) && !AllowedSpecialChars.Contains(c))
                {
                    return ValidationResult.Error($"Символ «{c}» не разрешён в пароле.\n\nДопустимые спецсимволы: {AllowedSpecialChars}");
                }
            }

            return ValidationResult.Success();
        }

        public static bool IsValid(string password)
        {
            return Validate(password).IsValid;
        }

        public static string GetRequirementsText()
        {
            return $"Требования к паролю:\n" +
                   $"• От {MinLength} до {MaxLength} символов\n" +
                   $"• Минимум одна латинская буква (a-z)\n" +
                   $"• Минимум одна цифра (0-9)\n" +
                   $"• Без пробелов и русских букв";
        }
    }

    public class ValidationResult
    {
        public bool IsValid { get; private set; }
        public string ErrorMessage { get; private set; } = string.Empty;

        private ValidationResult() { }

        public static ValidationResult Success()
        {
            return new ValidationResult { IsValid = true };
        }

        public static ValidationResult Error(string message)
        {
            return new ValidationResult { IsValid = false, ErrorMessage = message };
        }
    }
}
