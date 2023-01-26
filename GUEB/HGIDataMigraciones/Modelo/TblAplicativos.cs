namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblAplicativos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblAplicativos()
        {
            TblAplicativosActualizacion = new HashSet<TblAplicativosActualizacion>();
            TblEstacionesLic = new HashSet<TblEstacionesLic>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntIdAplicativo { get; set; }

        public int? IntEmpresa { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCod { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Required]
        [StringLength(50)]
        public string IntAplicativo { get; set; }

        [Required]
        [StringLength(50)]
        public string StrReferencia { get; set; }

        public int IntEdicion { get; set; }

        public int IntNroCompanias { get; set; }

        public int IntNroEmpresas { get; set; }

        public int IntNroEstaciones { get; set; }

        public int IntNroAccesos { get; set; }

        public DateTime? DatFecha { get; set; }

        public DateTime? DatFechaFin { get; set; }

        public int IntEstacionesComprados { get; set; }

        public int IntEtapa { get; set; }

        public int IntTipo { get; set; }

        public int IntEstado { get; set; }

        public DateTime? DatFechaAct { get; set; }

        [StringLength(200)]
        public string StrIp { get; set; }

        [StringLength(50)]
        public string StrSerial { get; set; }

        public string StrObservacionVerificacion { get; set; }

        [StringLength(1)]
        public string Borrar { get; set; }

        [StringLength(50)]
        public string StrDP1 { get; set; }

        [StringLength(50)]
        public string StrDPS1 { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTerceroDP1 { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTerceroDPS1 { get; set; }

        [StringLength(255)]
        public string StrObservaciones { get; set; }

        public Guid IdSeguridad { get; set; }

        [StringLength(200)]
        public string StrIpWeb { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblAplicativosActualizacion> TblAplicativosActualizacion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEstacionesLic> TblEstacionesLic { get; set; }
    }
}
