namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblMaximoMinimo")]
    public partial class TblMaximoMinimo
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntBodega { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntMaximo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntMinimo { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUbicacion { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblBodegas TblBodegas { get; set; }

        public virtual TblProductos TblProductos { get; set; }

        public virtual TblUbicaciones TblUbicaciones { get; set; }
    }
}
