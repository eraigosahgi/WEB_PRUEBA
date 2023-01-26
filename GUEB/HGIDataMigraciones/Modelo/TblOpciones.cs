namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblOpciones
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblOpciones()
        {
            TblOpcXPerfil = new HashSet<TblOpcXPerfil>();
            TblOpcXUsuario = new HashSet<TblOpcXUsuario>();
        }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Aplicacion { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IdOpcion { get; set; }

        [StringLength(255)]
        public string Descripcion { get; set; }

        [StringLength(50)]
        public string Menu { get; set; }

        public int Edicion { get; set; }

        [StringLength(50)]
        public string control { get; set; }

        [StringLength(50)]
        public string OpcionPadre { get; set; }

        public int IdImagen { get; set; }

        public bool Auditoria { get; set; }

        public short IntActual { get; set; }

        public short IntHabAuditoria { get; set; }

        [StringLength(255)]
        public string StrUrl { get; set; }

        [StringLength(50)]
        public string StrClaseCss { get; set; }

        public short IntTipo { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblOpcXPerfil> TblOpcXPerfil { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblOpcXUsuario> TblOpcXUsuario { get; set; }
    }
}
