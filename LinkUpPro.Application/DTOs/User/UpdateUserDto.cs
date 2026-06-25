namespace LinkUpPro.Application.DTOs.User
{
    public class UpdateUserDto
    {
        public required string Id { get; set; }
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required string Phone { get; set; }
        public string? ProfilePhoto { get; set; } = string.Empty;

        // Campos condicionales para el cambio de contraseña
        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
        public string? ConfirmPassword { get; set; }
    }
}