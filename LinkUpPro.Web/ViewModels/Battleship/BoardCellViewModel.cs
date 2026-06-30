namespace LinkUpPro.Web.ViewModels.Battleship
{
    public class BoardCellViewModel
    {
        public int Row { get; set; }
        public int Column { get; set; }

        public bool HasShip { get; set; }
        public bool IsHit { get; set; }
        public bool WasAttacked { get; set; }

        public string? AttackResult { get; set; }
    }
}
