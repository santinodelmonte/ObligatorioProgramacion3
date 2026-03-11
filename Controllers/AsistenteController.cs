using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Obligatorio2Prog3.Models;
using Obligatorio2Prog3.Datos;


namespace Obligatorio2Prog3.Controllers
{
    public class AsistenteController : Controller
    {

        private readonly ApplicationDbContext _context;

        public AsistenteController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult AddAsistente()
        {
            ViewData["CentrosCulturales"] = _context.CentrosCulturales.ToList();
            ViewData["Talleres"] = _context.Talleres.ToList();
            return View(new Asistente());
        }

        [HttpPost]
        public IActionResult AddAsistente(Asistente asistente, int[] talleresSeleccionados)
        {
            if (!ModelState.IsValid)
            {
                ViewData["CentrosCulturales"] = _context.CentrosCulturales.ToList();
                ViewData["Talleres"] = _context.Talleres.ToList();
                return View(asistente);
            }
            _context.Asistentes.Add(asistente);
            _context.SaveChanges();  


            foreach (var tallerId in talleresSeleccionados ?? Array.Empty<int>())
            {
                var at = new AsistenteTaller
                {
                    AsistenteId = asistente.AsistenteId,
                    TallerId = tallerId,
                    Calificacion = 0
                };
                _context.AsistenteTalleres.Add(at);
            }
            _context.SaveChanges();

            return RedirectToAction("ListAsistente");
        }

        public IActionResult ListAsistente()
        {
            var asistentes = _context.Asistentes
                .Include(a => a.CentroAsociado)
                .ToList();
            return View(asistentes);
        }

        [HttpPost]
        public IActionResult DeleteAsistente(int id)
        {
            var asistente = _context.Asistentes.Find(id);

            if (asistente != null)
            {
                var relaciones = _context.AsistenteTalleres
                    .Where(at => at.AsistenteId == id)
                    .ToList();
                _context.AsistenteTalleres.RemoveRange(relaciones);
                _context.Asistentes.Remove(asistente);
                _context.SaveChanges();
            }

            return RedirectToAction("ListAsistente");
        }

        public IActionResult UpdateAsistente(int id)
        {
            var asistente = _context.Asistentes
                .Include(a => a.TalleresInscritos)
                    .ThenInclude(at => at.Taller)
                .FirstOrDefault(a => a.AsistenteId == id);

            if (asistente == null)
                return NotFound();

            ViewData["CentrosCulturales"] = _context.CentrosCulturales.ToList();
            ViewData["Talleres"] = _context.Talleres.ToList();
            return View(asistente);
        }


        [HttpPost]
        public IActionResult UpdateAsistente(Asistente asistente,
                                     int[] talleresSeleccionados,
                                     int[] calificaciones)
        {
            _context.Asistentes.Update(asistente);
            _context.SaveChanges();

            var anteriores = _context.AsistenteTalleres
                .Where(at => at.AsistenteId == asistente.AsistenteId)
                .ToList();
            _context.AsistenteTalleres.RemoveRange(anteriores);
            _context.SaveChanges();

            if (talleresSeleccionados != null)
            {
                for (int idx = 0; idx < talleresSeleccionados.Length; idx++)
                {
                    var tallerId = talleresSeleccionados[idx];
                    var calif = (calificaciones != null && calificaciones.Length > idx)
                                   ? calificaciones[idx]
                                   : 0;

                    var at = new AsistenteTaller
                    {
                        AsistenteId = asistente.AsistenteId,
                        TallerId = tallerId,
                        Calificacion = calif
                    };
                    _context.AsistenteTalleres.Add(at);
                }
                _context.SaveChanges();
            }

            return RedirectToAction("ListAsistente");
        }

        public IActionResult DetailsAsistente(int id)
        {
            var asistente = _context.Asistentes
                .Include(a => a.CentroAsociado)
                .Include(a => a.TalleresInscritos)
                    .ThenInclude(at => at.Taller)
                .FirstOrDefault(a => a.AsistenteId == id);

            if (asistente == null)
                return NotFound();

            return View(asistente);
        }


        [HttpPost]
        public IActionResult DeleteAssignedTaller(int asistenteId, int tallerId)
        {
            var at = _context.AsistenteTalleres
                .FirstOrDefault(x => x.AsistenteId == asistenteId && x.TallerId == tallerId);
            if (at != null)
            {
                _context.AsistenteTalleres.Remove(at);
                _context.SaveChanges();
            }
            return RedirectToAction("DetailsAsistente", new { id = asistenteId });
        }

        public IActionResult TopAsistentes() //Recibo los 5 asistentes con más talleres inscritos
        {
            var top5 = _context.Asistentes
                .Include(a => a.CentroAsociado)
                .Include(a => a.TalleresInscritos)
                .OrderByDescending(a => a.TalleresInscritos.Count)
                .Take(5)
                .ToList();

            return View(top5);
        }

        public IActionResult AsistentesSinRecurso(int? recursoId)
        {
            ViewData["Recursos"] = _context.Recursos.ToList();
            ViewData["Selected"] = recursoId;

            if (recursoId == null)
            {
                return View(new List<Asistente>());
            }

            var salasConRecurso = _context.RecursoSalas
                .Where(rs => rs.RecursoId == recursoId.Value)
                .Select(rs => rs.SalaId)
                .ToList();


            var talleresConRecurso = _context.Talleres
                .Where(t => salasConRecurso.Contains(t.SalaId))
                .Select(t => t.TallerId)
                .ToList();

            var asistentesConRecurso = _context.AsistenteTalleres
                .Where(at => talleresConRecurso.Contains(at.TallerId))
                .Select(at => at.AsistenteId)
                .Distinct()
                .ToList();

            var asistentesSinRecurso = _context.Asistentes
                .Where(a => !asistentesConRecurso.Contains(a.AsistenteId))
                .ToList();

            return View(asistentesSinRecurso);
        }

    }
}
