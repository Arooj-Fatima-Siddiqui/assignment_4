using System;
using System.ComponentModel.DataAnnotations;

namespace assignment_4.Models
{
    public class Citizen
    {
        [Key]
        public int CitizenId { get; set; }
        [Required]
        [StringLength(100)]
        public string? FullName { get; set; }
        [Required]
        [StringLength(13, MinimumLength = 13)]
        [RegularExpression(@"^\d{5}-\d{7}-\d{1}$",
            ErrorMessage = "CNIC format must be XXXXX-XXXXXXX-X")]
        public string? CNIC { get; set; }
        [Required]
        [StringLength(100)]
        public string? FatherName { get; set; }
        [Required]
        public DateTime DateOfBirth { get; set; }
        [Required]
        [StringLength(20)]
        public string? Gender { get; set; }
        [Required]
        [StringLength(250)]
        public string? Address { get; set; }
        [Required]
        [StringLength(20)]
        public string? MaritalStatus { get; set; }
        [Required]
        [StringLength(50)]
        public string Nationality { get; set; } = "Pakistani";
        public bool IsAlive { get; set; } = true;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public virtual ICollection<CitizenUpdateRequest> UpdateRequests { get; set; }
    }
}