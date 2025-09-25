namespace SIMS.Models
{
    public class User
    {
        public int Id { get; set; }  // Primary key
        public string Username { get; set; }
        public string Password { get; set; }  // ⚠️ In real projects, store hashed passwords
    }
}
