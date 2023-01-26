namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblVendedores
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblVendedores()
        {
            TblDocPagos = new HashSet<TblDocPagos>();
            TblDocumentos = new HashSet<TblDocumentos>();
            TblOportunidadesEntradas = new HashSet<TblOportunidadesEntradas>();
            TblParametrosComisiones = new HashSet<TblParametrosComisiones>();
            TblVinculados = new HashSet<TblVinculados>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdVendedor { get; set; }

        [StringLength(50)]
        public string StrNombre { get; set; }

        [StringLength(50)]
        public string StrCargo { get; set; }

        [StringLength(50)]
        public string StrCedula { get; set; }

        [StringLength(50)]
        public string StrSupervisor { get; set; }

        public short? IntListaPrecios { get; set; }

        [StringLength(50)]
        public string StrReferencia { get; set; }

        [StringLength(10)]
        public string StrPwd { get; set; }

        public short IntEstado { get; set; }

        [StringLength(50)]
        public string StrVendDato1 { get; set; }

        [StringLength(50)]
        public string StrSucursal { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocPagos> TblDocPagos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDocumentos> TblDocumentos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblOportunidadesEntradas> TblOportunidadesEntradas { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblParametrosComisiones> TblParametrosComisiones { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblVinculados> TblVinculados { get; set; }
    }
}
