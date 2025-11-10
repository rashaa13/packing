using System.ComponentModel.DataAnnotations;

namespace packing.Models
{
    public class category

    {
        [Key]
        public int id { get; set; }
        [Required]
        public string name { get; set; }
        public string description { get; set; }
        public int displayorder { get; set; }     

    }
}
