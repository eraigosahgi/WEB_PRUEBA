namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblParametrosContabilidadNom")]
    public partial class TblParametrosContabilidadNom
    {
        [Key]
        [Column(Order = 0)]
        public int IntId { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntEmpresa { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntTipo { get; set; }

        public int IntDestino { get; set; }

        public int IntSeccion { get; set; }

        [Required]
        [StringLength(10)]
        public string StrConcepto { get; set; }

        [StringLength(50)]
        public string IntValor { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSucursal { get; set; }

        [Required]
        [StringLength(100)]
        public string StrCcosto { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        [Required]
        [StringLength(50)]
        public string StrEPPF { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorcentaje { get; set; }

        public int StrNaturaleza { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaPCGA { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaNIIF { get; set; }

        [StringLength(50)]
        public string StrComprobante { get; set; }

        public DateTime? StrFecha { get; set; }

        [StringLength(50)]
        public string StrDocumento { get; set; }

        [StringLength(50)]
        public string StrDocRef { get; set; }

        [Required]
        [StringLength(50)]
        public string StrNit { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero2 { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSucursalCon { get; set; }

        [Required]
        [StringLength(100)]
        public string StrCcostoCon { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSubCCostoCon { get; set; }

        [StringLength(50)]
        public string IntBase { get; set; }

        [Required]
        [StringLength(50)]
        public string IntRegimen { get; set; }

        [StringLength(50)]
        public string StrDetalle { get; set; }

        public short IntVigente { get; set; }

        [Required]
        [StringLength(50)]
        public string StrAgrupar { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
