using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace RetailConnect.Models
{
    public class Products
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Product name is required")]
        [StringLength(100)]
        public string PName { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [StringLength(1000)]
        public string Description { get; set; }

        [Precision(18, 2)]
        [Required(ErrorMessage = "Price is required")]
        public decimal Price { get; set; }

        [Required]
        [StringLength(50)]
        public string Category { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        public bool IsActive { get; set; }

        [Required(ErrorMessage = "Image is required")]
        public byte[] Image { get; set; }
    }
}
