namespace LinkUpPro.Domain.Entities
{
    public class User
    {
        public string Id {get; private set;} = string.Empty;
        public string Name {get; private set;} = string.Empty;     
        public string LastName {get; private set;} = string.Empty;     
        public string ProfilePhoto {get; private set;} = string.Empty;     
    }
}