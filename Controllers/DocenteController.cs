using Microsoft.AspNetCore.Mvc;
using Obligatorio2Prog3.Datos;
using Obligatorio2Prog3.Models;

namespace Obligatorio2Prog3.Controllers
{
    public class DocenteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DocenteController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult AddDocente()
        {
            return View();
        }


        [HttpPost]
        public IActionResult AddDocente(Docente docente)
        {
            _context.Docentes.Add(docente);
            _context.SaveChanges();
            return RedirectToAction("ListDocente");
        }


        public IActionResult ListDocente()
        {
            List<Docente> docentes = _context.Docentes.ToList();
            return View(docentes);
        }

        [HttpPost]
        public IActionResult DeleteDocente(int id)
        {
            Docente docente = _context.Docentes.Find(id);
            _context.Docentes.Remove(docente);
            _context.SaveChanges();

            return RedirectToAction("ListDocente");
        }


        public IActionResult UpdateDocente(int idDocente)
        {
            Docente docente = _context.Docentes.Find(idDocente);
            return View(docente);
        }


        [HttpPost]
        public IActionResult UpdateDocente(Docente docente)
        {
            _context.Docentes.Update(docente);
            _context.SaveChanges();
            return RedirectToAction("ListDocente");
        }
    }
}
