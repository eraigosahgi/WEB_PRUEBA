namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblParDiferidos
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrSucursal { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrCCosto { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrDocumento { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntModo { get; set; }

        public DateTime? DatFecha { get; set; }

        public int IntValor { get; set; }

        public int IntTiempo { get; set; }

        [StringLength(50)]
        public string StrCuentaDep { get; set; }

        [StringLength(50)]
        public string StrCuentaGasto { get; set; }

        [StringLength(50)]
        public string StrCuentaCredito { get; set; }

        [StringLength(50)]
        public string StrDetalle { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrDiferido { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntAmortizacion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntAmortizacionMes { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntSaldo { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }
    }
}
