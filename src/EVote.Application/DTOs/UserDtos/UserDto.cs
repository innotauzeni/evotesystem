namespace EVote.Application.DTOs.UserDtos
{
    public class UserDto
    {
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}".Trim();
        public string? DisplayName { get; set; }
        public string? ProfileImageUrl { get; set; }
        public string? PhoneNumber { get; set; }
        
        // Company Association
        public int? CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public string? EmployeeId { get; set; }
        public string? Department { get; set; }
        public string? JobTitle { get; set; }
        public string? Position { get; set; }
        
        // Verification
        public string VerificationStatus { get; set; } = "Pending";
        public bool IsVerified { get; set; } = false;
        
        // Status
        public bool IsActive { get; set; }
        public bool EmailConfirmed { get; set; }
        public bool HasVoted { get; set; } = false;
        
        // Roles
        public List<string> Roles { get; set; } = new List<string>();
        
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginDate { get; set; }
    }
}
