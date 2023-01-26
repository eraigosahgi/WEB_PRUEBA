namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblContactos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblContactos()
        {
            TblContactosCargo = new HashSet<TblContactosCargo>();
            TblContactosReferencia = new HashSet<TblContactosReferencia>();
        }

        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrIdContacto { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [StringLength(100)]
        public string StrApellidos { get; set; }

        [StringLength(100)]
        public string StrNombres { get; set; }

        public DateTime? DatFechaNac { get; set; }

        [StringLength(50)]
        public string StrCargo { get; set; }

        [StringLength(50)]
        public string StrProfesion { get; set; }

        [StringLength(50)]
        public string StrParentesco { get; set; }

        [StringLength(200)]
        public string StrMail { get; set; }

        [StringLength(50)]
        public string StrTelefono { get; set; }

        [StringLength(50)]
        public string StrExtension { get; set; }

        [StringLength(50)]
        public string StrCelular { get; set; }

        public DateTime? DatFechaAct { get; set; }

        public int? IntPerfil { get; set; }

        public Guid IdSeguridad { get; set; }

        [StringLength(80)]
        public string StrDireccion { get; set; }

        [StringLength(50)]
        public string StrCiudad { get; set; }

        public virtual TblCiudades TblCiudades { get; set; }

        public virtual TblParentesco TblParentesco { get; set; }

        public virtual TblProfesiones TblProfesiones { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblContactosCargo> TblContactosCargo { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblContactosReferencia> TblContactosReferencia { get; set; }
    }
}
