using System.ComponentModel.DataAnnotations;

namespace FraudChecker.Dtos
{
    public class ClaimRequestDto
    {
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Amount must be non-negative.")]
        public decimal Amount { get; set; }

        [Required]
        [Range(18, 120, ErrorMessage = "Age must be between 18 and 120.")]
        public int Age { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "PreviousClaims must be zero or positive.")]
        public int PreviousClaims { get; set; }
    }
}