namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblPlanContablePCGA")]
    public partial class TblPlanContablePCGA
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblPlanContablePCGA()
        {
            TblConDetalleDocumentos = new HashSet<TblConDetalleDocumentos>();
            TblDetalleDocumentosGastos = new HashSet<TblDetalleDocumentosGastos>();
            TblDetallePagos = new HashSet<TblDetallePagos>();
            TblPresupuesto = new HashSet<TblPresupuesto>();
        }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrIdCuenta { get; set; }

        [StringLength(100)]
        public string StrDescripcion { get; set; }

        public short IntTercero { get; set; }

        public short IntSaldoTercero { get; set; }

        public short IntTercero2 { get; set; }

        public short IntSaldoTercero2 { get; set; }

        public short IntReferencia { get; set; }

        public short IntSaldoRef { get; set; }

        public short IntSucursal { get; set; }

        public short IntSubCCosto { get; set; }

        public short IntCCosto { get; set; }

        public short IntActivoFijo { get; set; }

        public short IntBase { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorcentaje { get; set; }

        public short IntBase2 { get; set; }

        public short IntEstado { get; set; }

        [StringLength(50)]
        public string StrCuentaEQ { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblConDetalleDocumentos> TblConDetalleDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetalleDocumentosGastos> TblDetalleDocumentosGastos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDetallePagos> TblDetallePagos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblPresupuesto> TblPresupuesto { get; set; }
    }
}
