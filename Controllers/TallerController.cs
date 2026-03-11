using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Obligatorio2Prog3.Datos;
using Obligatorio2Prog3.Models;
using System.Threading;

namespace Obligatorio2Prog3.Controllers
{
    public class TallerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TallerController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult AddTaller()
        {
            List<Docente> docentes = _context.Docentes.ToList();
            List<Sala> salas = _context.Salas.ToList();
            ViewData["Docentes"] = docentes;
            ViewData["Salas"] = salas;
            return View(new Taller());
        }

        [HttpPost]
        public IActionResult AddTaller(Taller taller)
        {
            Sala sala = _context.Salas.Find(taller.SalaId);
            try
            {
                if (sala.CapacidadMaxima < taller.CapacidadMaxima)
                {
                    ModelState.AddModelError("", "No se puede agregar un taller que exceda la capacidad maxima de la sala");
                }

                if (!ModelState.IsValid)
                {
                    ViewData["Docentes"] = _context.Docentes.ToList();
                    ViewData["Salas"] = _context.Salas.ToList();
                    return View(taller);
                }

                _context.Talleres.Add(taller);
                _context.SaveChanges();
                return RedirectToAction("ListTaller");
            }
            catch (Exception)
            {
                ModelState.AddModelError("", "Error interno en el sistema");

                ViewData["Docentes"] = _context.Docentes.ToList();
                ViewData["Salas"] = _context.Salas.ToList();
                return View(taller);
            }
        }

        public IActionResult ListTaller()
        {
            List<Taller> talleres = _context.Talleres
                .Include(t => t.DocenteResponsable)
                .Include(t => t.Sala)
                .ToList();

            return View(talleres);
        }

        [HttpPost]
        public IActionResult DeleteTaller(int id)
        {
            var relaciones = _context.AsistenteTalleres
                .Where(at => at.TallerId == id)
                .ToList();
            if (relaciones.Any())
            {
                _context.AsistenteTalleres.RemoveRange(relaciones);
                _context.SaveChanges();
            }

            var taller = _context.Talleres.Find(id);
            if (taller != null)
            {
                _context.Talleres.Remove(taller);
                _context.SaveChanges();
            }

            return RedirectToAction("ListTaller");
        }

        public IActionResult UpdateTaller(int idTaller)
        {
            Taller t = _context.Talleres.Find(idTaller);
            List<Docente> docentes = _context.Docentes.ToList();
            ViewData["Docentes"] = docentes;
            List<Sala> salas = _context.Salas.ToList();
            ViewData["Salas"] = salas;
            return View(t);
        }

        [HttpPost]
        public IActionResult UpdateTaller(Taller taller)
        {
            _context.Talleres.Update(taller);
            _context.SaveChanges();
            return RedirectToAction("ListTaller");
        }

        public IActionResult DetailsTaller(int id)
        {
            var taller = _context.Talleres
                .Include(t => t.DocenteResponsable)
                .Include(t => t.Sala)
                .Include(t => t.Asistentes)                
                    .ThenInclude(at => at.Asistente)       
                .FirstOrDefault(t => t.TallerId == id);

            if (taller == null)
                return NotFound();

            return View(taller);
        }


    }
}
