namespace InventoryManagement
{
    public static class AuthValidator
    {
        public static ValidationResult ValidateSignUp(string fullName, string username, string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                return ValidationResult.Failure("Full Name is required!");
            }

            string trimmedUsername = username?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(trimmedUsername) || trimmedUsername.Length < 3)
            {
                return ValidationResult.Failure("Username must be at least 3 characters long!");
            }

            if (trimmedUsername.Contains(" "))
            {
                return ValidationResult.Failure("Username cannot contain spaces!");
            }

            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                return ValidationResult.Failure("Password must be at least 6 characters long!");
            }

            if (password != confirmPassword)
            {
                return ValidationResult.Failure("Passwords do not match!");
            }

            return ValidationResult.Success();
        }

        public static ValidationResult ValidateSignIn(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return ValidationResult.Failure("Username is required!");
            }

            if (string.IsNullOrEmpty(password))
            {
                return ValidationResult.Failure("Password is required!");
            }

            return ValidationResult.Success();
        }
    }
}
