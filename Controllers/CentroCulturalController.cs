using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Obligatorio2Prog3.Datos;
using Obligatorio2Prog3.Models;

namespace Obligatorio2Prog3.Controllers
{
    public class CentroCulturalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CentroCulturalController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult AddCentro()
        {
            List<Coordinador> coordinadores = _context.Coordinadores.ToList();
            ViewData["Coordinadores"] = coordinadores;
            return View(new CentroCultural());
        }

        [HttpPost]
        public IActionResult AddCentro(CentroCultural centro)
        {
                _context.CentrosCulturales.Add(centro);
                _context.SaveChanges();
                return RedirectToAction("ListCentro");
        }

        public IActionResult ListCentro()
        {
            List<CentroCultural> centros = _context.CentrosCulturales.Include(t => t.Coordinador).ToList();
            return View(centros);
        }

        [HttpPost]
        public IActionResult DeleteCentro(int id)
        {
            CentroCultural c = _context.CentrosCulturales.Find(id);
            _context.CentrosCulturales.Remove(c);
            _context.SaveChanges();

            return RedirectToAction("ListCentro");
        }

        public IActionResult UpdateCentro(int idCentro)
        {
            List<Coordinador> coordinadores = _context.Coordinadores.ToList();
            ViewData["Coordinadores"] = coordinadores;
            CentroCultural c = _context.CentrosCulturales.Find(idCentro);
            return View(c);
        }

        [HttpPost]
        public IActionResult UpdateCentro(CentroCultural centro)
        {
            _context.CentrosCulturales.Update(centro);
            _context.SaveChanges();
            return RedirectToAction("ListCentro");
        }
    }
}
