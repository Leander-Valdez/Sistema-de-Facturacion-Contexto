using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFacturacion.Data.Modelo;

public partial class Factura
{
    [Key]
    public int Id { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal ToTal { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal PagoCon { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Cambio { get; set; }

    public DateTime Fecha { get; set; }

    [InverseProperty("Factura")]
    public virtual ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
