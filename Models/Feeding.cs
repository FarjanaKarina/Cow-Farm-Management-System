using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace CowFarm.Models
{
    public class Feeding
    {
        public int Id { get; set; }

        // 🐄 Linked Cow
        [Required(ErrorMessage = "Please select a cow.")]
        [Display(Name = "Cow")]
        public int CowId { get; set; }

        [ForeignKey("CowId")]
        [ValidateNever]
        public Cow Cow { get; set; }

        // 📅 Feeding date
        [Required(ErrorMessage = "Please enter the feeding date.")]
        [DataType(DataType.Date)]
        [CustomValidation(typeof(Feeding), nameof(ValidateDate))]
        [Display(Name = "Feeding Date")]
        public DateTime Date { get; set; }

        // 🌾 Type of feed (Grass, Grain, etc.)
        [Required(ErrorMessage = "Please enter the feed type.")]
        [Display(Name = "Feed Type")]
        public string FeedType { get; set; }

        // ⚖️ Quantity of feed
        [Required(ErrorMessage = "Please enter the feed quantity.")]
        [Range(0.1, 50, ErrorMessage = "Quantity must be between 0.1 and 50 Kg.")]
        [Display(Name = "Quantity (Kg)")]
        public decimal Quantity { get; set; }

        // 📝 Optional remarks
        [Display(Name = "Remarks")]
        public string? Remarks { get; set; }

        // ✅ Prevents selecting future dates
        public static ValidationResult ValidateDate(DateTime date, ValidationContext context)
        {
            if (date.Date > DateTime.Today)
                return new ValidationResult("Date cannot be in the future.");
            return ValidationResult.Success;
        }
    }
}
