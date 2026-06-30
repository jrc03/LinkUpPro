namespace LinkUpPro.Web.ViewModels.Battleship
{
    public class FinishedGameViewModel
    {
        public Guid Id { get; set; }

        public string FriendName { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public DateTime? FinishedAt { get; set; }
        public double DurationHours { get; set; }

        public string Result { get; set; } = string.Empty;
        public string WinnerName { get; set; } = string.Empty;
    }
}
