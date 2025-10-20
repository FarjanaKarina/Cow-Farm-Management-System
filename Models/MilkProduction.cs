using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CowFarm.Models
{
    public class MilkProduction
    {
        public int Id { get; set; }

        // 🐄 Link to Cow (Foreign Key)
        [Required(ErrorMessage = "Please select a cow.")]
        [Display(Name = "Cow")]
        public int CowId { get; set; }

        [ForeignKey("CowId")]
        [ValidateNever] // ✅ Prevents ASP.NET from trying to validate navigation property
        public Cow Cow { get; set; }

        // 📅 Date of Milk Production
        [Required(ErrorMessage = "Please enter a date.")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(MilkProduction), nameof(ValidateDate))]
        public DateTime Date { get; set; }

        // 🥛 Quantity of Milk
        [Required(ErrorMessage = "Please enter the milk quantity.")]
        [Range(0.1, 100, ErrorMessage = "Quantity must be greater than 0.")]
        public decimal Quantity { get; set; }

        // 🌅 Morning / Evening shift
        [Required(ErrorMessage = "Please select a shift.")]
        public string Shift { get; set; }

        // 📝 Remarks about production
        public string? Remarks { get; set; }

        // 🧠 Custom validation to prevent future dates
        public static ValidationResult ValidateDate(DateTime date, ValidationContext context)
        {
            if (date.Date > DateTime.Today)
                return new ValidationResult("Date cannot be in the future.");
            return ValidationResult.Success;
        }
    }
}
