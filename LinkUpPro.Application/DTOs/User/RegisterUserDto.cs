namespace LinkUpPro.Application.DTOs.User
{
    public class RegisterUserDto
    {
        public required string Id {get; set;}    

        // para identity
        public required string Email { get; set; }
        public required string UserName { get; set; }
        public required string Password { get; set; }
        public required string ConfirmPassword {get; set;} // exclusivamente para la validación

        // para domain
        public required string Name { get; set; }
        public required string LastName { get; set; }
        public required string Phone { get; set; }
        public required string ProfilePhoto { get; set; }    
    }
}