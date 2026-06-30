namespace LinkUpPro.Web.ViewModels.Battleship
{
    public class ActiveGameViewModel
    {
        public Guid Id { get; set; }

        public string FriendName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public double DurationHours { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
