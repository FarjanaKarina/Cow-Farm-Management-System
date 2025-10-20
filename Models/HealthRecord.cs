using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CowFarm.Models
{
    public class HealthRecord
    {
        public int Id { get; set; }

        // 🐄 Linked Cow
        [Required(ErrorMessage = "Please select a cow.")]
        [Display(Name = "Cow")]
        public int CowId { get; set; }

        [ForeignKey("CowId")]
        [ValidateNever]
        public Cow Cow { get; set; }

        // 🩺 Date of checkup
        [Required(ErrorMessage = "Please enter the checkup date.")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(HealthRecord), nameof(ValidateDate))]
        [Display(Name = "Checkup Date")]
        public DateTime CheckupDate { get; set; }

        // ⚕️ Diagnosis
        [Required(ErrorMessage = "Please enter the diagnosis.")]
        public string Diagnosis { get; set; }

        // 💊 Treatment (optional)
        [Display(Name = "Treatment")]
        public string? Treatment { get; set; }

        // 👩‍⚕️ Veterinarian name
        [Required(ErrorMessage = "Please enter the veterinarian name.")]
        [Display(Name = "Veterinarian Name")]
        public string VetName { get; set; }

        // 📝 Optional remarks
        [Display(Name = "Remarks")]
        public string? Remarks { get; set; }

        // ✅ Prevents selecting future dates
        public static ValidationResult ValidateDate(DateTime date, ValidationContext context)
        {
            if (date.Date > DateTime.Today)
                return new ValidationResult("Checkup date cannot be in the future.");
            return ValidationResult.Success;
        }
    }
}
