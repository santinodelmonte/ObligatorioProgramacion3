using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Obligatorio2Prog3.Datos;
using Obligatorio2Prog3.Models;

namespace Obligatorio2Prog3.Controllers
{
    public class CoordinadorController : Controller
    {
        private readonly ApplicationDbContext _context;
        public CoordinadorController(ApplicationDbContext context)
        {
            this._context = context;
        }

        public IActionResult AddCoordinador()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddCoordinador(Coordinador c)
        {
            _context.Coordinadores.Add(c);
            _context.SaveChanges();
            return RedirectToAction("ListCoordinador");
        }

        public IActionResult ListCoordinador()
        {
            List<Coordinador> coordinadores = _context.Coordinadores.ToList();
            return View(coordinadores);
        }

        [HttpPost]
        public IActionResult DeleteCoordinador(string nombre)
        {
            Coordinador c = _context.Coordinadores.Find(nombre);
            _context.Coordinadores.Remove(c);
            _context.SaveChanges();

            return RedirectToAction("ListCoordinador");
        }

        public IActionResult UpdateCoordinador(string nombreCoordinador)
        {
            Coordinador c = _context.Coordinadores.Find(nombreCoordinador);
            return View(c);
        }

        [HttpPost]
        public IActionResult UpdateCoordinador(Coordinador c)
        {
            _context.Coordinadores.Update(c);
            _context.SaveChanges();
            return RedirectToAction("ListCoordinador");
        }
    }
}

