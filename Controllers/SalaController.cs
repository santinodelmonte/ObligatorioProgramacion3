using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using Obligatorio2Prog3.Datos;
using Obligatorio2Prog3.Models;

namespace Obligatorio2Prog3.Controllers
{
    public class SalaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SalaController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult AddSala()
        {
            ViewData["CentrosCulturales"] = _context.CentrosCulturales.ToList();
            ViewData["Recursos"] = _context.Recursos
                .Where(r => r.Disponible)
                .ToList();
            return View(new Sala());
        }

        [HttpPost]
        public IActionResult AddSala(Sala sala, int[] recursosSeleccionados)
        {
            if (!ModelState.IsValid)
            {
                ViewData["CentrosCulturales"] = _context.CentrosCulturales.ToList();
                ViewData["Recursos"] = _context.Recursos.Where(r => r.Disponible).ToList();
            }

            _context.Salas.Add(sala);
            _context.SaveChanges();  

            foreach (var recId in recursosSeleccionados ?? Array.Empty<int>())
            {
                _context.RecursoSalas.Add(new RecursoSala
                {
                    SalaId = sala.SalaId,
                    RecursoId = recId
                });
                var recurso = _context.Recursos.Find(recId);
                if (recurso != null)
                {
                    recurso.Disponible = false;
                    _context.Recursos.Update(recurso);
                }
            }
            _context.SaveChanges();

            return RedirectToAction("ListSala");
        }

        public IActionResult ListSala()
        {
            var salas = _context.Salas
                .Include(s => s.Centro)
                .Include(s => s.RecursoSalas)
                    .ThenInclude(rs => rs.Recurso)
                .ToList();
            return View(salas);
        }

        [HttpPost]
        public IActionResult DeleteSala(int id)
        {
            var asignaciones = _context.RecursoSalas
                .Where(rs => rs.SalaId == id)
                .ToList();

            foreach (var rs in asignaciones)
            {
                var recurso = _context.Recursos.Find(rs.RecursoId);
                if (recurso != null)
                {
                    recurso.Disponible = true;
                    _context.Recursos.Update(recurso);
                }
            }

            if (asignaciones.Any())
            {
                _context.RecursoSalas.RemoveRange(asignaciones);
            }

            _context.SaveChanges();
            var sala = _context.Salas.Find(id);
            if (sala != null)
            {
                _context.Salas.Remove(sala);
                _context.SaveChanges();
            }

            return RedirectToAction("ListSala");
        }

        public IActionResult UpdateSala(int id)
        {
            var sala = _context.Salas
                .Include(s => s.RecursoSalas)
                    .ThenInclude(rs => rs.Recurso)
                .FirstOrDefault(s => s.SalaId == id);

            if (sala == null)
                return NotFound();

            ViewData["CentrosCulturales"] = _context.CentrosCulturales.ToList();
            ViewData["Recursos"] = _context.Recursos.ToList();
            return View(sala);
        }

        [HttpPost]
        public IActionResult UpdateSala(Sala sala, int[] recursosSeleccionados)
        {
            if (!ModelState.IsValid)
            {
                ViewData["CentrosCulturales"] = _context.CentrosCulturales.ToList();
                ViewData["Recursos"] = _context.Recursos.ToList();
                return View(sala);
            }

            _context.Salas.Update(sala);
            _context.SaveChanges();


            var prev = _context.RecursoSalas.Where(rs => rs.SalaId == sala.SalaId).ToList();
            foreach (var rs in prev)
            {
                var recurso = _context.Recursos.Find(rs.RecursoId);
                if (recurso != null)
                {
                    recurso.Disponible = true;
                    _context.Recursos.Update(recurso);
                }
            }
            _context.RecursoSalas.RemoveRange(prev);
            _context.SaveChanges();

            foreach (var recId in recursosSeleccionados ?? Array.Empty<int>())
            {
                _context.RecursoSalas.Add(new RecursoSala
                {
                    SalaId = sala.SalaId,
                    RecursoId = recId
                });

                var recurso = _context.Recursos.Find(recId);
                if (recurso != null)
                {
                    recurso.Disponible = false;
                    _context.Recursos.Update(recurso);
                }
            }
            _context.SaveChanges();

            return RedirectToAction("ListSala");
        }

        public IActionResult DetailsSala(int id)
        {
            var sala = _context.Salas
                .Include(s => s.Centro)
                .Include(s => s.RecursoSalas)
                    .ThenInclude(rs => rs.Recurso)
                .FirstOrDefault(s => s.SalaId == id);

            if (sala == null)
                return NotFound();

            return View(sala);
        }

        [HttpPost]
        public IActionResult DeleteAssignedRecurso(int salaId, int recursoId)
        {
            var rs = _context.RecursoSalas
                .FirstOrDefault(x => x.SalaId == salaId && x.RecursoId == recursoId);
            if (rs != null)
            {
                _context.RecursoSalas.Remove(rs);
                _context.SaveChanges();
            }
            return RedirectToAction("DetailsSala", new { id = salaId });
        }
    }
}
