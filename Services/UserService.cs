using SIMS.Models;

namespace SIMS.Services
{
    public class UserService
    {
        private readonly List<User> _users = new()
        {
            new User { Username = "admin", Password = "1234" },
            new User { Username = "test", Password = "abcd" }
        };

        public User? ValidateUser(string username, string password)
        {
            return _users.FirstOrDefault(u =>
                u.Username == username && u.Password == password);
        }
    }
}
