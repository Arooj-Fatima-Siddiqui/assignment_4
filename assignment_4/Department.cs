using System.ComponentModel.DataAnnotations;

namespace assignment_4.Models
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        [StringLength(100)]
        public string DepartmentName { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public virtual ICollection<CitizenUpdateRequest> UpdateRequests { get; set; }
        public virtual ICollection<ApplicationUser> Users { get; set; }
    }
}