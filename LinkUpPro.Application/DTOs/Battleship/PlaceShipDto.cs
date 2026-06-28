namespace LinkUpPro.Application.DTOs.Battleship
{
    public class PlaceShipDto
    {
        public Guid GameId { get; set; }
        public string PlayerId { get; set; } = string.Empty;

        public int Size { get; set; }

        public int StartRow { get; set; }
        public int StartColumn { get; set; }

        public string Direction { get; set; } = string.Empty;
    }
}