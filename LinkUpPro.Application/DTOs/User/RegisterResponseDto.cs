namespace LinkUpPro.Application.DTOs.User
{
    public class RegisterResponseDto
    {
        public required string Id {get; set;}        
        public bool IsVerified {get; set;}
        public bool HasError {get; set;}
        public string? Error {get; set;}        
    }
}