namespace Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Role { get; set; } = "Student";
    public string? AvatarUrl { get; set; }
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public Student? StudentProfile { get; set; }
    public InstructorProfile? InstructorProfile { get; set; }
    public ICollection<Course> CreatedCourses { get; set; } = new List<Course>();
    public ICollection<Group> Groups { get; set; } = new List<Group>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public string? ResetCode { get; set; }
    public DateTime? ResetCodeExpiresAt { get; set; }
    public int ResetCodeAttempts { get; set; }
}