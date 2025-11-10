using System;
using System.ComponentModel.DataAnnotations;

namespace packing.Models
{
    public class JobApplication
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Phone { get; set; }

        [StringLength(100)]
        public string Position { get; set; }

        public string CvFilePath { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.Now;
    }
}
