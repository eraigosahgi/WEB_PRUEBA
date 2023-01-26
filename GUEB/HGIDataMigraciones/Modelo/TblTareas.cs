namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblTareas
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblTareas()
        {
            TblTareasParametros = new HashSet<TblTareasParametros>();
            TblTareasProgramacion = new HashSet<TblTareasProgramacion>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdTarea { get; set; }

        [Required]
        [StringLength(50)]
        public string StrIdTipoTarea { get; set; }

        [Required]
        [StringLength(10)]
        public string StrIdFrecuencia { get; set; }

        public int IntEmpresa { get; set; }

        [Required]
        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public short IntEstado { get; set; }

        public int IntAplicacion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUsuario { get; set; }

        public short IntNotificaLog { get; set; }

        public short IntRegistrosPorUsuario { get; set; }

        public short IntRegistrosPorTercero { get; set; }

        public DateTime DatFecha { get; set; }

        public DateTime DatFechaUltEjec { get; set; }

        public DateTime DatFechaProxEjec { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblTareasParametros> TblTareasParametros { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblTareasProgramacion> TblTareasProgramacion { get; set; }
    }
}
