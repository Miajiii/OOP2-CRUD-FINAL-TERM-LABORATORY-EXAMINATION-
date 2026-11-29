namespace InventoryManagement
{
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }

        public static ValidationResult Success()
        {
            return new ValidationResult { IsValid = true };
        }

        public static ValidationResult Failure(string message)
        {
            return new ValidationResult { IsValid = false, ErrorMessage = message };
        }
    }

    public static class InventoryValidator
    {
        public static ValidationResult Validate(string name, int categoryIndex, string quantityText, string priceText)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return ValidationResult.Failure("Product Name is required!");
            }

            if (categoryIndex == -1)
            {
                return ValidationResult.Failure("Please select a valid Category!");
            }

            if (!int.TryParse(quantityText.Trim(), out int qty) || qty < 0)
            {
                return ValidationResult.Failure("Please enter a valid non-negative integer for Quantity!");
            }

            if (!decimal.TryParse(priceText.Trim(), out decimal price) || price < 0)
            {
                return ValidationResult.Failure("Please enter a valid non-negative amount for Unit Price!");
            }

            return ValidationResult.Success();
        }
    }
}
