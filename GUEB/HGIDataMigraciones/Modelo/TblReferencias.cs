namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblReferencias
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblReferencias()
        {
            TblDocumentos = new HashSet<TblDocumentos>();
            TblEncCabeza = new HashSet<TblEncCabeza>();
            TblEventos = new HashSet<TblEventos>();
            TblReferenciasTercero = new HashSet<TblReferenciasTercero>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdReferencia { get; set; }

        [StringLength(200)]
        public string StrDescripcion { get; set; }

        [StringLength(50)]
        public string StrMarca { get; set; }

        [StringLength(50)]
        public string StrModelo { get; set; }

        [StringLength(50)]
        public string StrSerie { get; set; }

        [StringLength(50)]
        public string StrMotor { get; set; }

        [StringLength(50)]
        public string StrChasis { get; set; }

        [StringLength(50)]
        public string StrCapacidad { get; set; }

        [StringLength(50)]
        public string StrMastil { get; set; }

        public DateTime? DatFecha { get; set; }

        [StringLength(50)]
        public string StrProveedor { get; set; }

        public short IntValidacion { get; set; }

        [StringLength(50)]
        public string StrTipoCombustible { get; set; }

        public int? IntControl { get; set; }

        public int? IntControlActual { get; set; }

        public int? IntControlMes { get; set; }

        public DateTime? DatFechaControl { get; set; }

        [StringLength(50)]
        public string StrLinea { get; set; }

        [StringLength(4)]
        public string StrAnoFab { get; set; }

        public DateTime? DatFecha1 { get; set; }

        public DateTime? DatFecha2 { get; set; }

        public DateTime? DatFecha3 { get; set; }

        public DateTime? DatFecha4 { get; set; }

        public short IntMarcado { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocumentos> TblDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEncCabeza> TblEncCabeza { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEventos> TblEventos { get; set; }

        public virtual TblReferenciaLinea TblReferenciaLinea { get; set; }

        public virtual TblReferenciaMarca TblReferenciaMarca { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblReferenciasTercero> TblReferenciasTercero { get; set; }
    }
}
