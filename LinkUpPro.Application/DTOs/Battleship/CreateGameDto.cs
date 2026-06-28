namespace LinkUpPro.Application.DTOs.Battleship
{
    public class CreateGameDto
    {
        public string CreatorId { get; set; } = string.Empty;
        public string OpponentId { get; set; } = string.Empty;
    }
}