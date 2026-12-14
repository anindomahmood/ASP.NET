using System.ComponentModel.DataAnnotations;

namespace ValidationToEF.Models
{

    public class  AllowedPrice :ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if(value != null)
            {
                double price = (double)value;
                if (price <= 0)
                {
                    return new ValidationResult(ErrorMessage ?? "Price must be a positive number.");
                }
            }
            return ValidationResult.Success;
        }
    }

    public class  AllowName : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if(value != null)
            {
                string name = (string)value;
                if (double.TryParse(name, out _))
                {
                    return new ValidationResult(ErrorMessage ?? "Product name should be a valid string not a number.");
                }
            }
            return ValidationResult.Success;
        }
    }
    public class Product
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "Product name is required.")]
        [AllowName(ErrorMessage = "Product name should be a valid string not a number.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Product price is required.")]
        [AllowedPrice(ErrorMessage = "Price must be a positive number.")]
        public double? Price { get; set; }
    }
}
