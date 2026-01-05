using Microsoft.AspNetCore.Identity;

namespace assignment_4
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; }
        public int? DepartmentId { get; set; }
    }
}