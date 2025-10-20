using System;
using System.ComponentModel.DataAnnotations;

namespace CowFarm.Models
{
    public enum Gender { Male, Female }
    public enum Status { Healthy, Sick, Recovering, Deceased, Pregnant }

    public class Cow
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Breed is required")]
        public string Breed { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Birth Date")]
        [CustomValidation(typeof(Cow), nameof(ValidateBirthDate))]
        public DateTime BirthDate { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Required]
        public Status Status { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "Weight must be greater than zero")]
        public decimal Weight { get; set; }

        // Custom birth date validation
        public static ValidationResult ValidateBirthDate(DateTime birthDate, ValidationContext context)
        {
            if (birthDate > DateTime.Today)
                return new ValidationResult("Birth date cannot be in the future.");
            return ValidationResult.Success;
        }
    }
}
