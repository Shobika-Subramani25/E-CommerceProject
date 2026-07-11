using System.ComponentModel.DataAnnotations;

namespace E_CommerceProject.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        [Range(0, 999999)]
        public decimal Price { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [Required]
        public string ImageUrl { get; set; } = string.Empty;
    }
}

