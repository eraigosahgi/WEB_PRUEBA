namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblConceptosNom")]
    public partial class TblConceptosNom
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblConceptosNom()
        {
            TblConceptoEmpleado = new HashSet<TblConceptoEmpleado>();
            TblLiqConceptos = new HashSet<TblLiqConceptos>();
            TblLiquidacion = new HashSet<TblLiquidacion>();
            TblNoLiquidables = new HashSet<TblNoLiquidables>();
            TblNovedadesG = new HashSet<TblNovedadesG>();
            TblNovedadesP = new HashSet<TblNovedadesP>();
            TblNovedadesTurnoG = new HashSet<TblNovedadesTurnoG>();
            TblNovedadesTurnoP = new HashSet<TblNovedadesTurnoP>();
            TblSaldosNom = new HashSet<TblSaldosNom>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdConcepto { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntRecargo { get; set; }

        public short IntTipoConcepto { get; set; }

        public int IntOperacion { get; set; }

        public short IntFormaLiquida { get; set; }

        public int IntValorBase { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntRecargoFestivo { get; set; }

        public int IntBase { get; set; }

        public short IntCtaCte { get; set; }

        public short IntControlSaldo { get; set; }

        public short IntRestaHorasBase { get; set; }

        [StringLength(50)]
        public string StrConceptoDed { get; set; }

        public short IntPrioridad { get; set; }

        public short IntPeriodicidad { get; set; }

        [Required]
        [StringLength(6)]
        public string StrUnidad { get; set; }

        [Required]
        [StringLength(50)]
        public string StrGrupoUGPP { get; set; }

        public short IntLiquidaPorEmpleado { get; set; }

        public short IntGrupo { get; set; }

        public short IntTipoAusentismo { get; set; }

        public int IntOperacionHoras { get; set; }

        public short IntEstado { get; set; }

        public short IntHaceBase1 { get; set; }

        public short IntHaceBase2 { get; set; }

        public short IntHaceBase3 { get; set; }

        public short IntHaceBase4 { get; set; }

        public short IntHaceBase5 { get; set; }

        public short IntHaceBase6 { get; set; }

        public short IntHaceBase7 { get; set; }

        public short IntHaceBase8 { get; set; }

        public short IntHaceBase9 { get; set; }

        public short IntHaceBase10 { get; set; }

        public short IntHaceBase11 { get; set; }

        public short IntHaceBaseH1 { get; set; }

        public short IntHaceBaseH2 { get; set; }

        public short IntHaceBaseH3 { get; set; }

        public short IntHaceBaseH4 { get; set; }

        public short IntHaceBaseH5 { get; set; }

        public short IntHaceBaseH6 { get; set; }

        public short IntHaceBaseH7 { get; set; }

        public short IntHaceBaseH8 { get; set; }

        public short IntHaceBaseH9 { get; set; }

        public short IntHaceBaseH10 { get; set; }

        public short IntHaceBaseH11 { get; set; }

        public short IntHaceBaseFestivos { get; set; }

        public short IntHaceBaseOtrosIBC { get; set; }

        [StringLength(50)]
        public string StrPeriodicidad { get; set; }

        [StringLength(150)]
        public string StrDescripcionPago { get; set; }

        [StringLength(150)]
        public string StrBeneficiarioPago { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorcentajeBase { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntPorBaseParaFiscales { get; set; }

        public Guid IdSeguridad { get; set; }

        [StringLength(50)]
        public string StrCodigoDian { get; set; }

        [Required]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblConceptoEmpleado> TblConceptoEmpleado { get; set; }

        public virtual TblGruposUGPP TblGruposUGPP { get; set; }

        public virtual TblTipoConceptosNom TblTipoConceptosNom { get; set; }

        public virtual TblUnidades TblUnidades { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblLiqConceptos> TblLiqConceptos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblLiquidacion> TblLiquidacion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblNoLiquidables> TblNoLiquidables { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblNovedadesG> TblNovedadesG { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblNovedadesP> TblNovedadesP { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblNovedadesTurnoG> TblNovedadesTurnoG { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblNovedadesTurnoP> TblNovedadesTurnoP { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblSaldosNom> TblSaldosNom { get; set; }
    }
}
