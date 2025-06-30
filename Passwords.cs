using System.Text.Json.Serialization;

namespace combot
{
    public struct Passwords
    {
        public string PasswordHash { get; set; }
        public string username { get; set; }
    }
}
