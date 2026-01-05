using assignment_4.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace assignment_4
{
    public class CitizenUpdateRequest
    {
        [Key]
        public int RequestId { get; set; }
        [Required]
        public int CitizenId { get; set; }
        [ForeignKey("CitizenId")]
        public virtual Citizen? Citizen { get; set; }
        [Required]
        public int RequestedByDepartmentId { get; set; }
        [ForeignKey("RequestedByDepartmentId")]
        public virtual Department? Department { get; set; }
        public string? RequestedField { get; set; }
        [StringLength(250)]
        public string? OldValue { get; set; }
        [Required]
        [StringLength(250)]
        public string? NewValue { get; set; }
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending";
        public DateTime RequestedDate { get; set; } = DateTime.UtcNow;
        public DateTime? ProcessedDate { get; set; }

        [StringLength(500)]
        public string AdminComments { get; set; }
    }
}