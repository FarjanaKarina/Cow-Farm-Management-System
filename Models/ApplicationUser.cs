using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace CowFarm.Models
{
    public class ApplicationUser: IdentityUser
    {
        [Required]
        [StringLength(20)]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;
    }
}
