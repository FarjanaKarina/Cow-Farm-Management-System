using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CowFarm.Models
{
    public class Vaccine
    {
        public int Id { get; set; }

        // 🐄 Link to Cow (Foreign Key)
        [Required(ErrorMessage = "Please select a cow.")]
        [Display(Name = "Cow")]
        public int CowId { get; set; }

        [ForeignKey("CowId")]
        [ValidateNever] // ✅ Prevent validation loop for navigation property
        public Cow Cow { get; set; }

        // 💉 Vaccine Name
        [Required(ErrorMessage = "Please enter the vaccine name.")]
        [StringLength(100)]
        [Display(Name = "Vaccine Name")]
        public string VaccineName { get; set; }

        // 📅 Date vaccine was given
        [Required(ErrorMessage = "Please select the vaccination date.")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(Vaccine), nameof(ValidateVaccineDate))]
        [Display(Name = "Vaccination Date")]
        public DateTime VaccinationDate { get; set; }

        // 🔔 Next scheduled vaccine date (for upcoming vaccine reminders)
        [Required(ErrorMessage = "Please enter the next vaccination date.")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(Vaccine), nameof(ValidateNextDate))]
        [Display(Name = "Next Due Date")]
        public DateTime NextDueDate { get; set; }

        // 🧑‍⚕️ Veterinarian who gave the vaccine
        [Required(ErrorMessage = "Please enter the veterinarian's name.")]
        [StringLength(100)]
        [Display(Name = "Veterinarian Name")]
        public string VetName { get; set; }

        // 📝 Remarks (optional)
        [Display(Name = "Remarks")]
        public string? Remarks { get; set; }

        // 🧠 Validation: Vaccine date cannot be in the future
        public static ValidationResult ValidateVaccineDate(DateTime date, ValidationContext context)
        {
            if (date.Date > DateTime.Today)
                return new ValidationResult("Vaccination date cannot be in the future.");
            return ValidationResult.Success;
        }

        // 🧠 Validation: Next due date must be in the future and after the vaccination date
        public static ValidationResult ValidateNextDate(DateTime nextDate, ValidationContext context)
        {
            var instance = context.ObjectInstance as Vaccine;
            if (nextDate.Date <= DateTime.Today)
                return new ValidationResult("Next due date must be a future date.");
            if (instance != null && nextDate.Date <= instance.VaccinationDate)
                return new ValidationResult("Next due date must be after the vaccination date.");
            return ValidationResult.Success;
        }
    }
}
