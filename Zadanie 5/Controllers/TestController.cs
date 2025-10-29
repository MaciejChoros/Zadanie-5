using Microsoft.AspNetCore.Mvc;
using Zadanie_5.Models;
using Zadanie_5.Data;

namespace Zadanie_5.Controllers
{
    public class TestController : Controller
    {
        private readonly AppDbContext _context;

        public TestController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var klienci = _context.Klienci.ToList();
            return View(klienci);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Klient klient)
        {
            if (ModelState.IsValid)
            {
                _context.Klienci.Add(klient);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(klient);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var klient = _context.Klienci.Find(id);
            if (klient == null) return NotFound();
            return View(klient);
        }

        [HttpPost]
        public IActionResult Edit(Klient klient)
        {
            if (ModelState.IsValid)
            {
                _context.Klienci.Update(klient);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(klient);
        }


        [HttpGet]
        public IActionResult Delete(int id)
        {
            var klient = _context.Klienci.Find(id);
            if (klient == null) return NotFound();
            return View(klient);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var klient = _context.Klienci.Find(id);
            if (klient != null)
            {
                _context.Klienci.Remove(klient);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
