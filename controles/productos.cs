using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiEmpresa.Models
{
    [Table("productos")]
    public class Producto
    {
        [Key]
        public int id_producto { get; set; }

        [Required, StringLength(10)]
        public string? codigo { get; set; }

        [Required, StringLength(50)]
        public string? producto { get; set; }

        [StringLength(300)]
        public string? descripcion { get; set; }

        [StringLength(50)]
        public string? presentacion { get; set; }

        [Column(TypeName = "decimal(8,2)")]
        public decimal? precio_costo { get; set; }

        [Required]
        public DateTime fecha_vencimiento { get; set; }
    }
}