using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CowFarm.Models
{
    public class Expense
    {
        public int Id { get; set; }

        // 💰 Type of expense (Feed, Medicine, Maintenance, etc.)
        [Required(ErrorMessage = "Please select an expense type.")]
        [Display(Name = "Expense Type")]
        public string ExpenseType { get; set; }

        // 💸 Amount spent
        [Required(ErrorMessage = "Please enter the expense amount.")]
        [Range(0.1, 100000, ErrorMessage = "Amount must be greater than 0.")]
        public decimal Amount { get; set; }

        // 📅 Date of expense
        [Required(ErrorMessage = "Please enter the expense date.")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(Expense), nameof(ValidateDate))]
        [Display(Name = "Expense Date")]
        public DateTime Date { get; set; }

        // 📝 Description (optional)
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
