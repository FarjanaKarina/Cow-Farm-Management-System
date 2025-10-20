using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CowFarm.Models
{
    public class Income
    {
        public int Id { get; set; }

        // 💰 Type of income (Milk Sale, Cow Sale, etc.)
        [Required(ErrorMessage = "Please select an income type.")]
        [Display(Name = "Income Type")]
        public string IncomeType { get; set; }

        // 💵 Amount earned
        [Required(ErrorMessage = "Please enter the income amount.")]
        [Range(0.1, 100000, ErrorMessage = "Amount must be greater than 0.")]
        public decimal Amount { get; set; }

        // 📅 Date of income
        [Required(ErrorMessage = "Please enter the income date.")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(Income), nameof(ValidateDate))]
        [Display(Name = "Income Date")]
        public DateTime Date { get; set; }

        // 📝 Optional description
        [Display(Name = "Description")]
        public string? Description { get; set; }

        // ✅ Prevents selecting future dates
        public static ValidationResult ValidateDate(DateTime date, ValidationContext context)
        {
            if (date.Date > DateTime.Today)
                return new ValidationResult("Date cannot be in the future.");
            return ValidationResult.Success;
        }
    }
}
