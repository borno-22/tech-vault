using System.ComponentModel.DataAnnotations;
using TechVault.Data;

namespace TechVault.Validations
{
    public class UniqueEmailAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var email = value?.ToString()?.Trim();
            if (string.IsNullOrEmpty(email))
            {
                return ValidationResult.Success;
            }

            var dbContext = validationContext.GetService(typeof(TechVaultDbContext)) as TechVaultDbContext;
            if (dbContext == null)
            {
                return ValidationResult.Success;
            }

            bool exists = dbContext.Users.Any(u => u.Email.ToLower() == email.ToLower());
            if (exists)
            {
                return new ValidationResult(ErrorMessage ?? "This email address is already registered.");
            }

            return ValidationResult.Success;
        }
    }
}