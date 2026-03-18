using System.ComponentModel.DataAnnotations;

namespace App.Data.DTOs
{
    public class CreateAccountRequest
    {
        [Required(ErrorMessage = "Name cannot be empty.")]
        public string Name { get; set; } = string.Empty;
        public decimal SavingsBalance { get; set; }
        public decimal CheckingBalance { get; set; }
    }
}