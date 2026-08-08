using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisitorPassMonitoringSystem.Models;
using VisitorPassMonitoringSystem.Repositories;

namespace VisitorPassMonitoringSystem.Controllers
{
    [Authorize]
    public class VisitorController : Controller
    {
        private readonly IVisitorRepository _repository;

        public VisitorController(IVisitorRepository repository)
        {
            _repository = repository;
        }

        
        public IActionResult Index(string searchTerm)
        {
            var visitors = _repository.Search(searchTerm);
            return View(visitors);
        }

       
        public IActionResult Create()
        {
            return View();
        }

       
        [HttpPost]
        public IActionResult Create(Visitor visitor)
        {
            if (!ModelState.IsValid)
                return View(visitor);

            visitor.PassNumber = $"VP-{DateTime.Now:yyyyMMddHHmmss}";
            visitor.EntryDateTime = DateTime.Now;
            visitor.Status = "Inside Building";

            _repository.Add(visitor);

            return RedirectToAction(nameof(Index));
        }

        
        public IActionResult Details(int id)
        {
            var visitor = _repository.GetById(id);

            if (visitor == null)
                return RedirectToAction(nameof(Index));

            return View(visitor);
        }

        
        public IActionResult Edit(int id)
        {
            var visitor = _repository.GetById(id);

            if (visitor == null)
                return RedirectToAction(nameof(Index));

            return View(visitor);
        }

        
        [HttpPost]
        public IActionResult Edit(Visitor visitor)
        {
            if (!ModelState.IsValid)
                return View(visitor);

            var existing = _repository.GetById(visitor.Id);

            if (existing == null)
                return RedirectToAction(nameof(Index));

            visitor.PassNumber = existing.PassNumber;
            visitor.EntryDateTime = existing.EntryDateTime;
            visitor.ExitDateTime = existing.ExitDateTime;
            visitor.Status = existing.Status;

            _repository.Update(visitor);

            return RedirectToAction(nameof(Index));
        }

     
        public IActionResult Exit(int id)
        {
            var visitor = _repository.GetById(id);

            if (visitor == null)
                return RedirectToAction(nameof(Index));

            visitor.ExitDateTime = DateTime.Now;
            visitor.Status = "Left Building";

            _repository.Update(visitor);

            return RedirectToAction(nameof(Index));
        }
    }
}