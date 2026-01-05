using System.ComponentModel.DataAnnotations;

namespace assignment_4
{
    public class LoginDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }

    public class RegisterDTO
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }

        [Required]
        public string Role { get; set; } // Admin or DepartmentOfficer

        public int? DepartmentId { get; set; } // Required for DepartmentOfficer
    }

    public class AuthResponseDTO
    {
        public string Token { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public DateTime Expiration { get; set; }
    }

    // Citizen DTOs
    public class CitizenDTO
    {
        public int CitizenId { get; set; }
        public string FullName { get; set; }
        public string CNIC { get; set; }
        public string FatherName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string Address { get; set; }
        public string MaritalStatus { get; set; }
        public string Nationality { get; set; }
        public bool IsAlive { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class CreateCitizenDTO
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [RegularExpression(@"^\d{5}-\d{7}-\d{1}$")]
        public string CNIC { get; set; }

        [Required]
        public string FatherName { get; set; }

        [Required]
        public DateTime DateOfBirth { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string MaritalStatus { get; set; }
    }

    // Update Request DTOs
    public class CreateUpdateRequestDTO
    {
        [Required]
        public string CNIC { get; set; }

        [Required]
        public string RequestedField { get; set; }

        [Required]
        public string NewValue { get; set; }
    }

    public class UpdateRequestDTO
    {
        public int RequestId { get; set; }
        public int CitizenId { get; set; }
        public string CitizenName { get; set; }
        public string CNIC { get; set; }
        public string DepartmentName { get; set; }
        public string RequestedField { get; set; }
        public string OldValue { get; set; }
        public string NewValue { get; set; }
        public string Status { get; set; }
        public DateTime RequestedDate { get; set; }
    }

    public class ProcessUpdateRequestDTO
    {
        [Required]
        public int RequestId { get; set; }

        [Required]
        public string Action { get; set; } // Approve or Reject

        public string AdminComments { get; set; }
    }
}