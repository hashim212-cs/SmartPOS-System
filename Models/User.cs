namespace SmartPOS_System.Models
{
    /// <summary>
    /// Represents an application user for login and management screens.
    /// </summary>
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public int IsDeleted { get; set; }
    }
}
