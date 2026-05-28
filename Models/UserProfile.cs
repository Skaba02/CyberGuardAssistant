namespace CyberGuardAssistant.Models
{
    // Stores information about the current user session
    // This is carried over from Part 1 and extended with memory fields for Part 2
    public class UserProfile
    {
        public string Username { get; set; } = "Guest";
        public bool WantsToExit { get; set; }
        public DateTime SessionStart { get; set; } = DateTime.Now;

        // Part 2 addition: remember the user's favourite cybersecurity topic
        public string FavouriteTopic { get; set; } = "";

        public UserProfile(string name)
        {
            Username = string.IsNullOrWhiteSpace(name) ? "Guest" : name.Trim();
        }
    }
}
