using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaFacturacion.Data.Modelo;

[Index("FacturaId", Name = "IX_Productos_FacturaId")]
public partial class Producto
{
    [Key]
    public int Id { get; set; }

    public string? CodigoDeBarras { get; set; }

    public string? Descripcion { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal PrecioVenta { get; set; }

    public int Cantidad { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal Importe { get; set; }

    public int Existencia { get; set; }

    public int? FacturaId { get; set; }

    [ForeignKey("FacturaId")]
    [InverseProperty("Productos")]
    public virtual Factura? Factura { get; set; }
}
