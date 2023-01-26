namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblBancos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblBancos()
        {
            TblClases = new HashSet<TblClases>();
            TblFormasdePago = new HashSet<TblFormasdePago>();
            TblForPagos = new HashSet<TblForPagos>();
            TblNetos = new HashSet<TblNetos>();
            TblRecaudos = new HashSet<TblRecaudos>();
            TblSaldosBancos = new HashSet<TblSaldosBancos>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdBanco { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        [StringLength(50)]
        public string StrCuentaNIIF { get; set; }

        [StringLength(50)]
        public string StrCuentaPCGA { get; set; }

        [StringLength(50)]
        public string StrSucursal { get; set; }

        [StringLength(50)]
        public string StrCCosto { get; set; }

        [StringLength(50)]
        public string StrSubCCosto { get; set; }

        public int IntConsecutivo { get; set; }

        public short IntIncrementa { get; set; }

        public short IntFormatoEgreso { get; set; }

        public short IntTipoCuenta { get; set; }

        [StringLength(50)]
        public string StrNumCuenta { get; set; }

        public short IntConsElectronica { get; set; }

        [StringLength(50)]
        public string StrEntidad { get; set; }

        public int IntAch { get; set; }

        [StringLength(50)]
        public string StrTercero { get; set; }

        [StringLength(50)]
        public string StrId1 { get; set; }

        [StringLength(50)]
        public string StrOficina { get; set; }

        [StringLength(50)]
        public string StrComercioConfigId { get; set; }

        [StringLength(50)]
        public string StrComercioConfigDescrip { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblClases> TblClases { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblFormasdePago> TblFormasdePago { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblForPagos> TblForPagos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblNetos> TblNetos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblRecaudos> TblRecaudos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblSaldosBancos> TblSaldosBancos { get; set; }
    }
}
