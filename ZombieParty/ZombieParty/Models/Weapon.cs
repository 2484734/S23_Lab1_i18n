using System.ComponentModel.DataAnnotations;

namespace ZombieParty.Models
{
    public class Weapon : IValidatableObject
    {
        public int WeaponId { get; set; }

        [Display(Name = "Weapon's Name")]
        [StringLength(250, MinimumLength = 2, ErrorMessage = "StringLengthValidation")]
        public string Name { get; set; }

        [Display(Name = "Weapon's Description")]
        [MaxLength(2500, ErrorMessage = "MaxLengthValidation")]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        [Range(0, Double.MaxValue, ErrorMessage = "RangeValidation")]
        [Display(Name = "Force")]
        public decimal Force { get; set; }

        [Range(0, 100000, ErrorMessage = "RangeValidation")]
        [DataType(DataType.Currency)]
        [Display(Name = "Price")]
        public decimal Price { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Weapon's Image")]
        [DataType(DataType.ImageUrl)]
        public string? Image { get; set; }
        [Display(Name = "Quantity")]
        public int Qty { get; set; }

        [Display(Name = "Qty Bought")]
        public int QtyBought { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var item = validationContext.ObjectInstance as Weapon;
            if (item == null) yield break;
            if (string.IsNullOrWhiteSpace(item.Description)) yield break;
            if (item.Description.Split(" ").Length <= 3)
                yield return new ValidationResult("DescriptionWordCountValidation", new[] { "Description" });
        }
    }
}
