namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblLocales
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblLocales()
        {
            TblAsambleasDetalle = new HashSet<TblAsambleasDetalle>();
            TblDocumentos = new HashSet<TblDocumentos>();
            TblFacturaSerie = new HashSet<TblFacturaSerie>();
            TblLocalesApertura = new HashSet<TblLocalesApertura>();
            TblLocalesPropietarios = new HashSet<TblLocalesPropietarios>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdLocal { get; set; }

        [StringLength(150)]
        public string StrDescripcion { get; set; }

        public short? IntTipoLocal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntArea1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntArea2 { get; set; }

        [StringLength(50)]
        public string Matricula { get; set; }

        [StringLength(50)]
        public string StrPropietario { get; set; }

        [StringLength(50)]
        public string StrArrendatario { get; set; }

        [StringLength(50)]
        public string StrAdministrador { get; set; }

        [StringLength(50)]
        public string StrRepresentante { get; set; }

        [StringLength(50)]
        public string StrDelegado { get; set; }

        [StringLength(50)]
        public string StrUbicacion { get; set; }

        [StringLength(1000)]
        public string StrCaracteristicas { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVotos { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCoef1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCoef2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCoef3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCoef4 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCoef5 { get; set; }

        public int BloqueaIntereses { get; set; }

        public int BloqueaDF { get; set; }

        public int DiasSem1 { get; set; }

        public int DiasFest1 { get; set; }

        [StringLength(200)]
        public string Dias1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal Incentivo1 { get; set; }

        public int DiasSem2 { get; set; }

        public int DiasFest2 { get; set; }

        [StringLength(200)]
        public string Dias2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal Incentivo2 { get; set; }

        public int DiasSem3 { get; set; }

        public int DiasFest3 { get; set; }

        [StringLength(200)]
        public string Dias3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal Incentivo3 { get; set; }

        public short IntEstadoAsamblea { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntFactor1 { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblAsambleasDetalle> TblAsambleasDetalle { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocumentos> TblDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblFacturaSerie> TblFacturaSerie { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblLocalesApertura> TblLocalesApertura { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblLocalesPropietarios> TblLocalesPropietarios { get; set; }
    }
}
