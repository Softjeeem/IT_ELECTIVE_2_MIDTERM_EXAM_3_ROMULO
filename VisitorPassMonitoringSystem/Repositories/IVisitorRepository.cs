using VisitorPassMonitoringSystem.Models;

namespace VisitorPassMonitoringSystem.Repositories
{
    public interface IVisitorRepository
    {
        List<Visitor> GetAll();

        Visitor? GetById(int id);

        void Add(Visitor visitor);

        void Update(Visitor visitor);

        List<Visitor> Search(string searchTerm);
    }
}