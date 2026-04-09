using System.ComponentModel.DataAnnotations;

namespace ShoeStoreApi.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = null!;

        [MaxLength(100)]
        public string? Brand { get; set; }

        // European sizing, integer for simplicity
        public int Size { get; set; }

    // Category relation
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    // Optional image URL for product
    [MaxLength(1000)]
    public string? ImageUrl { get; set; }

        [Range(0, 10000)]
        public decimal Price { get; set; }

        public int Stock { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }
    }
}
