namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblEnsamble")]
    public partial class TblEnsamble
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrProductoPPal { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrProductoSecundario { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntTipo { get; set; }

        [Required]
        [StringLength(6)]
        public string StrUnidad { get; set; }

        [Required]
        [StringLength(50)]
        public string StrBodega { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCantidad { get; set; }

        [StringLength(255)]
        public string StrDetalle { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IntId { get; set; }

        public Guid IdSeguridad { get; set; }

        public int IntOrden { get; set; }

        public virtual TblProductos TblProductos { get; set; }

        public virtual TblProductos TblProductos1 { get; set; }
    }
}
