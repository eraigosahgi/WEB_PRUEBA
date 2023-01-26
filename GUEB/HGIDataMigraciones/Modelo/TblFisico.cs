namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblFisico")]
    public partial class TblFisico
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntAno { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntPeriodo { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string IntBodega { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrLote { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(50)]
        public string StrTalla { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(50)]
        public string StrColor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntFisico { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntEntradas { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntSalidas { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCantidad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntInicial { get; set; }

        public bool IntImprimir { get; set; }

        [StringLength(150)]
        public string StrObservaciones { get; set; }

        public Guid IdSeguridad { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(50)]
        public string StrUbicacion { get; set; }

        public virtual TblBodegas TblBodegas { get; set; }

        public virtual TblCalendarioAdm TblCalendarioAdm { get; set; }

        public virtual TblEmpresas TblEmpresas { get; set; }

        public virtual TblLotes TblLotes { get; set; }

        public virtual TblProductos TblProductos { get; set; }
    }
}
