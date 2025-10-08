namespace Chatty.Api.Models
{
    public class LoginDetails
    {
        public int UserID { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Nickname { get; set; } = string.Empty;
        public string HashedPassword { get; set; } = string.Empty;
        public int FailedLoginAttempts { get; set; }
        public DateTime? LockoutUntil { get; set; }
    }
}