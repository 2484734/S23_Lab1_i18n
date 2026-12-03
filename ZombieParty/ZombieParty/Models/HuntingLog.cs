using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ZombieParty.Models
{
    public class HuntingLog
    {
        public int Id { get; set; }
        [StringLength(25, MinimumLength = 5, ErrorMessage = "StringLengthValidation")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "ValidationRequired")]
        [Display(Name = "Hunting Log")]
        public string Title { get; set; }
        [StringLength(255, ErrorMessage = "StringLengthValidation")]
        [Display("Hunting Description")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "ValidationRequired")]
        public string Description { get; set; }
        public DateTime AdventureDate { get; set; }

        [ValidateNever]
        public virtual List<Zombie> Zombies { get; set; }
    }
}
