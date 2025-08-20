using System.ComponentModel.DataAnnotations.Schema;

namespace Supervision4x4_Difusion.Models
{
    [Table("supervisionesFortalezas")]
    public class Fortaleza
    {
        [Column("cveFortaleza")]
        public int Id { get; set; }

        [Column("fortaleza")]
        public string? Descripcion { get; set; }

        [Column("accion")]
        public string? Accion { get; set; }

        [Column("cveCategoria")]
        public int? CveCategoria { get; set; }

        [Column("cveSupervision")]
        public int CveSupervision { get; set; }

        [Column("cveActividad")]
        public int? CveActividad { get; set; }
    }
}
