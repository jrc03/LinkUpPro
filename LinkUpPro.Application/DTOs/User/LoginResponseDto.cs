namespace LinkUpPro.Application.DTOs.User
{
    public class LoginResponseDto
    {
        // identity
        public string Id { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public bool IsVerified { get; set; }

        // domain 
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        // control
        public bool HasError { get; set; }
        public string? Error { get; set; }
    }
}