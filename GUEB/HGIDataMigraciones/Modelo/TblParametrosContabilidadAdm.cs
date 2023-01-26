namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblParametrosContabilidadAdm")]
    public partial class TblParametrosContabilidadAdm
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntCabeza { get; set; }

        [Key]
        [Column(Order = 3)]
        public int IntId { get; set; }

        public short IntTipo { get; set; }

        [StringLength(50)]
        public string IntValor { get; set; }

        [StringLength(50)]
        public string StrFPago { get; set; }

        [Required]
        [StringLength(50)]
        public string IntTipoTercero { get; set; }

        [Required]
        [StringLength(50)]
        public string IntRegimenTercero { get; set; }

        [Required]
        [StringLength(50)]
        public string IntResp05 { get; set; }

        [Required]
        [StringLength(50)]
        public string StrParametro1Tercero { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTarActividad { get; set; }

        [StringLength(50)]
        public string StrCartera { get; set; }

        [StringLength(50)]
        public string StrVendedor { get; set; }

        [StringLength(100)]
        public string StrLinea { get; set; }

        [StringLength(50)]
        public string StrIva { get; set; }

        [StringLength(50)]
        public string StrImpuesto1 { get; set; }

        [StringLength(50)]
        public string StrIRetFte { get; set; }

        [StringLength(50)]
        public string StrSucursalF { get; set; }

        [StringLength(100)]
        public string StrCCostoF { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorcentaje { get; set; }

        public int? StrNaturaleza { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaPCGA { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaNIIF { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSucursal { get; set; }

        public int? IntOriCCosto { get; set; }

        [Required]
        [StringLength(100)]
        public string StrCCosto { get; set; }

        [Required]
        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDocumento { get; set; }

        [Required]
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
        public string StrAgrupar { get; set; }

        [StringLength(50)]
        public string StrDetalle { get; set; }

        [StringLength(50)]
        public string IntBase { get; set; }

        [StringLength(50)]
        public string IntBase2 { get; set; }

        public int IntVigente { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblTransacciones TblTransacciones { get; set; }
    }
}
