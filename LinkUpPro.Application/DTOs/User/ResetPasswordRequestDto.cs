namespace LinkUpPro.Application.DTOs.User
{
    public class ResetPasswordRequestDto
    {
        public required string Id { get; set; }
        public required string Token { get; set; }
        public required string Password { get; set; }
        public required string ConfirmPassword {get; set;}
    }
}