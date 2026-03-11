using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Obligatorio2Prog3.Datos;
using Obligatorio2Prog3.Models;

namespace Obligatorio2Prog3.Controllers
{
    public class RecursoController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RecursoController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult AddRecurso()
        {
            return View();
        }


        [HttpPost]
        public IActionResult AddRecurso(Recurso recurso)
        {
            try
            {

                if (!ModelState.IsValid)
                {
                    return View(recurso);
                }

                _context.Recursos.Add(recurso);
                _context.SaveChanges();
                return RedirectToAction("ListRecurso");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Error interno en el sistema");
                return View(recurso);
            }
        }

        public IActionResult ListRecurso()
        {
            var recursos = _context.Recursos
                .Include(r => r.RecursoSalas)
                    .ThenInclude(rs => rs.Sala)
                .ToList();
            return View(recursos);
        }


        [HttpPost]
        public IActionResult DeleteRecurso(int id)
        {
            var relaciones = _context.RecursoSalas
                .Where(rs => rs.RecursoId == id)
                .ToList();
            if (relaciones.Any())
            {
                _context.RecursoSalas.RemoveRange(relaciones);
                _context.SaveChanges();
            }

            var recurso = _context.Recursos.Find(id);
            if (recurso != null)
            {
                _context.Recursos.Remove(recurso);
                _context.SaveChanges();
            }

            return RedirectToAction("ListRecurso");
        }

        public IActionResult UpdateRecurso(int id)
        {
            var recurso = _context.Recursos.Find(id);
            if (recurso == null)
                return NotFound();

            return View(recurso);
        }


        [HttpPost]
        public IActionResult UpdateRecurso(Recurso recurso)
        {
            if (!ModelState.IsValid)
            {
                return View(recurso);
            }

            _context.Recursos.Update(recurso);
            _context.SaveChanges();
            return RedirectToAction("ListRecurso");
        }


        public IActionResult DetailsRecurso(int id)
        {
            var recurso = _context.Recursos
                .Include(r => r.RecursoSalas)
                    .ThenInclude(rs => rs.Sala)
                .FirstOrDefault(r => r.RecursoId == id);

            if (recurso == null)
                return NotFound();

            return View(recurso);
        }

        [HttpPost]
        public IActionResult DeleteAssignedSala(int recursoId, int salaId)
        {
            var rs = _context.RecursoSalas
                .FirstOrDefault(x => x.RecursoId == recursoId && x.SalaId == salaId);
            if (rs != null)
            {
                _context.RecursoSalas.Remove(rs);
                _context.SaveChanges();
            }
            return RedirectToAction("DetailsRecurso", new { id = recursoId });
        }
    }
}
