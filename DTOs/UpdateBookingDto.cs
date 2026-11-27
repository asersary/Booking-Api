using System.ComponentModel.DataAnnotations;
namespace BookingApi.DTOs
{   public class UpdateBookingDto : IValidatableObject
    {
        [Required]
        public DateTime? BookingDate { get; set; }
        [Required]
        public TimeSpan? StartTime { get; set; }
        [Required]
        public TimeSpan? EndTime { get; set; }
        [Required]
        public int CustomerId { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (StartTime.HasValue && EndTime.HasValue && EndTime.Value <= StartTime.Value)
            {
                yield return new ValidationResult("End time must be after start time.", new[] { nameof(EndTime) });
            }
        }
    }
}