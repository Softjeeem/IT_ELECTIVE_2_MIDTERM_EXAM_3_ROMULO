using VisitorPassMonitoringSystem.Models;

namespace VisitorPassMonitoringSystem.Repositories
{
    public interface IUserRepository
    {
        List<User> GetAll();

        User? GetByUsername(string username);

        void Add(User user);
    }
}