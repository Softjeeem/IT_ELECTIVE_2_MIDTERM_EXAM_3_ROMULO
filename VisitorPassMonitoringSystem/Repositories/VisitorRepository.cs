using VisitorPassMonitoringSystem.Models;

namespace VisitorPassMonitoringSystem.Repositories
{
    public class VisitorRepository : IVisitorRepository
    {
        private static List<Visitor> visitors = new();

        public List<Visitor> GetAll()
        {
            return visitors;
        }

        public Visitor? GetById(int id)
        {
            return visitors.FirstOrDefault(v => v.Id == id);
        }

        public void Add(Visitor visitor)
        {
            visitor.Id = visitors.Count + 1;
            visitors.Add(visitor);
        }

        public void Update(Visitor visitor)
        {
            var existing = GetById(visitor.Id);

            if (existing == null)
                return;

            existing.FirstName = visitor.FirstName;
            existing.LastName = visitor.LastName;
            existing.Company = visitor.Company;
            existing.ContactNumber = visitor.ContactNumber;
            existing.PersonToVisit = visitor.PersonToVisit;
            existing.Department = visitor.Department;
            existing.Purpose = visitor.Purpose;
            existing.EntryDateTime = visitor.EntryDateTime;
            existing.ExitDateTime = visitor.ExitDateTime;
            existing.Status = visitor.Status;
            existing.ValidIdPresented = visitor.ValidIdPresented;
            existing.Notes = visitor.Notes;
        }

        public List<Visitor> Search(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return visitors;

            return visitors.Where(v =>
                (!string.IsNullOrEmpty(v.PassNumber) &&
                 v.PassNumber.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))

                || (!string.IsNullOrEmpty(v.FirstName) &&
                    v.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))

                || (!string.IsNullOrEmpty(v.LastName) &&
                    v.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))

                || (!string.IsNullOrEmpty(v.Company) &&
                    v.Company.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))

                || (!string.IsNullOrEmpty(v.PersonToVisit) &&
                    v.PersonToVisit.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
            ).ToList();
        }
    }
}