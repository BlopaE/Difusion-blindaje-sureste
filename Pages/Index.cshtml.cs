using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Supervision4x4_Difusion.Data;
using Supervision4x4_Difusion.Models;
using System.Text.Json;

namespace Supervision4x4_Difusion.Pages
{
    public class IndexModel : PageModel
    {
        private ApplicationDbContext _context;
        private readonly ILogger<IndexModel> _logger;
        public Totales TotalesBD { get; set; }
        public List<Ubicacion> UbicacionesEnvio { get; set; }
        public string UbicacionesJSON { get; set; } = "[]";
        public IndexModel(ILogger<IndexModel> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public void OnGet()
        {
            List<Totales> lista = _context.Totales
                .FromSqlInterpolated<Totales>($"EXEC obtenerTotalesBD")
                .ToList();
            TotalesBD = lista.First();

            UbicacionesEnvio = _context.Ubicaciones
                .FromSqlInterpolated<Ubicacion>($"EXEC obtenerUbicacionesEnvio")
                .ToList();

            UbicacionesJSON = JsonSerializer.Serialize(UbicacionesEnvio);
        }
    }
}
