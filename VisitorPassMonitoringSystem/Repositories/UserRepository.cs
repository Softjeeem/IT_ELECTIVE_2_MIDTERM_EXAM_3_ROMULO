using VisitorPassMonitoringSystem.Models;

namespace VisitorPassMonitoringSystem.Repositories
{
    public class UserRepository : IUserRepository
    {
        private static List<User> users = new();

        public List<User> GetAll()
        {
            return users;
        }

        public User? GetByUsername(string username)
        {
            return users.FirstOrDefault(u => u.Username == username);
        }

        public void Add(User user)
        {
            user.Id = users.Count + 1;
            users.Add(user);
        }
    }
}