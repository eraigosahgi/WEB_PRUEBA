namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblReferenciasTercero")]
    public partial class TblReferenciasTercero
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrReferencia { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Key]
        [Column(Order = 3)]
        public DateTime DatFechaI { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCodLic { get; set; }

        [Required]
        [StringLength(50)]
        public string StrProducto { get; set; }

        public DateTime? DatFechaF { get; set; }

        public int? IntDocumento { get; set; }

        [StringLength(50)]
        public string StrComentario { get; set; }

        [StringLength(1000)]
        public string StrEspecificaciones { get; set; }

        public int IntCantidad { get; set; }

        public int IntMes { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorcentaje { get; set; }

        public bool? IntRenovacion { get; set; }

        public Guid IdSeguridad { get; set; }

        [Required]
        [StringLength(50)]
        public string StrVendedor { get; set; }

        [Required]
        [StringLength(50)]
        public string IntVinculado { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValorContrato { get; set; }

        public virtual TblReferencias TblReferencias { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }
    }
}
