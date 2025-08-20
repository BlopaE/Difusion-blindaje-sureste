using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Supervision4x4_Difusion.Data;
using Supervision4x4_Difusion.Models;
using System.Numerics;

namespace Supervision4x4_Difusion.Pages
{
    public class FortalezasModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public List<SelectListItem> Zonas { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? ZonaSeleccionada { get; set; }

        public List<SelectListItem> Procesos { get; set; }
        [BindProperty(SupportsGet = true)]

        public string? ProcesoSeleccionado { get; set; }
        [BindProperty(SupportsGet = true)]
        public string? TextoBusqueda { get; set; }

        public List<FortalezaDetalle> FortalezasDetalle { get; set; }
        private readonly IConfiguration _config;
        public string BaseUrlImagenes { get; set; } = string.Empty;
        //Para la paginacion
        public int TotalRegistros { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPaginas => (int)Math.Ceiling(decimal.Divide(TotalRegistros, PageSize));

        [BindProperty(SupportsGet = true)]
        public DateTime? FechaInicio { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? FechaFin { get; set; }

        public FortalezasModel(ApplicationDbContext context, IConfiguration config)
        {   
            _context = context;
            _config = config;
        }


        public async Task OnGetAsync(int pageNumber = 1, int pageSize = 20)
        {
            PageNumber = pageNumber;
            PageSize = pageSize;

            //Llenar las zonas desde la BD
            string cveDivision = _config["cveDivision"].ToString();
            var catZonas = await _context.Zonas
                .FromSqlInterpolated($"EXEC obtenerZonas @cveDivision={cveDivision}")
                .ToListAsync();

            Zonas = catZonas.Select(z => new SelectListItem
            {
                Value = z.cveZona,
                Text = z.zona
            }).ToList();

            //Llenar procesos desde la BD
            var catProcesos = await _context.Procesos
                .FromSqlInterpolated($"EXEC obtenerProcesos")
                .ToListAsync();

            Procesos = catProcesos.Select(p => new SelectListItem
            {
                Value = p.cveProceso.ToString(),
                Text = p.proceso
            }).ToList();


            BaseUrlImagenes = _config["Imagenes:BaseUrl"];
            
            var resultados = await _context.FortalezasDetalle
                .FromSqlInterpolated($@"
                    EXEC obtenerFortalezasXZonaProceso 
                    @cveZona={ZonaSeleccionada}, 
                    @cveProceso={ProcesoSeleccionado}, 
                    @TextoBusqueda={TextoBusqueda},
                    @fechaInicio={FechaInicio},
                    @fechaFin={FechaFin},
                    @pageNumber={pageNumber}, 
                    @pageSize={pageSize}")
                .ToListAsync();
            FortalezasDetalle = resultados;
            var primerResultado = resultados.FirstOrDefault();

            if (primerResultado != null)
            {
                
                TotalRegistros = primerResultado.total;
            }
            else
            {
                TotalRegistros = 0;
            }
        }
    }
}
