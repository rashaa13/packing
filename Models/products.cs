using System.ComponentModel.DataAnnotations;

namespace packing.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [StringLength(200)]
        public string ImagePath { get; set; }
    }
}
