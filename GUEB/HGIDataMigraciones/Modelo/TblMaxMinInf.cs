namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblMaxMinInf")]
    public partial class TblMaxMinInf
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrUsuario { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string IntBodega { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSaldo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntMaximo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntMinimo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntMenMin { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntMayMax { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntUnEmp { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPromedio { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntTransito { get; set; }

        [StringLength(50)]
        public string StrProveedor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPrecioCompra { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntReorden { get; set; }

        [Required]
        [StringLength(50)]
        public string StrMoneda { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
