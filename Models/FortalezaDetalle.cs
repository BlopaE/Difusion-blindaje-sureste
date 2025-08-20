namespace Supervision4x4_Difusion.Models
{
    public class FortalezaDetalle
    {
        public int cveFortaleza { get; set; }
        public int cveSupervision { get; set; }
        public string? cveZona { get; set; } 
        public string? zona { get; set; } 
        public string? proceso { get; set; } 
        public string? funcionCritica { get; set; }  
        public string? rpeResponsable { get; set; } 
        public string? nombreResponsable { get; set; }
        public string? fortaleza { get; set; } 
        public string? accion { get; set; }
        public string? categoria { get; set; }

        public string? rutaImagen { get; set; }
        public string? fecha { get; set; }

        //para saber el total de registros al paginar
        public int total { get; set; }
    }
}
