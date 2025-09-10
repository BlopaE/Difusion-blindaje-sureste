namespace Supervision4x4_Difusion.Models
{
    public class DebilidadDetalle
    {
        public int cveDebilidad { get; set; }
        public int cveSupervision { get; set; }
        public string? cveZona { get; set; }
        public string? zona { get; set; }
        public string? proceso { get; set; }
        public string? funcionCritica { get; set; }
        public string? rpeResponsable { get; set; }
        public string? nombreResponsable { get; set; }
        public string? debilidad { get; set; }
        public string? accionTomada { get; set; }
        public string? categoria { get; set; }
        public string? nivelAcercamiento { get; set; }
        public string? estatus { get; set; }
        public int cveEstatus { get; set; }
        public string? rutaImagen { get; set; }
        public string? fechaCaptura { get; set; }
        public string? fechaLimite { get; set; }

        //para saber el total de registros al paginar
        public int total { get; set; }
    }
}
