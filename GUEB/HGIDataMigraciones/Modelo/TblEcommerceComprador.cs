namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblEcommerceComprador")]
    public partial class TblEcommerceComprador
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblEcommerceComprador()
        {
            TblEcommerceDoc = new HashSet<TblEcommerceDoc>();
        }

        [Key]
        public Guid Guid { get; set; }

        [Required]
        [StringLength(2)]
        public string StrTipoId { get; set; }

        [Required]
        [StringLength(50)]
        public string IntIdentificacion { get; set; }

        [Required]
        [StringLength(100)]
        public string StrNombres { get; set; }

        [Required]
        [StringLength(100)]
        public string StrApellidos { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTelefono { get; set; }

        [Required]
        [StringLength(200)]
        public string StrMail { get; set; }

        [Required]
        [StringLength(80)]
        public string StrDireccion { get; set; }

        [Required]
        [StringLength(80)]
        public string StrCodPostal { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCiudad { get; set; }

        public DateTime DatFecha { get; set; }

        [StringLength(256)]
        public string StrClave { get; set; }

        [StringLength(256)]
        public string StrCodClave { get; set; }

        public bool BitValidadoMail { get; set; }

        public bool BitValidadoTercero { get; set; }

        public short IntPerfil { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEcommerceDoc> TblEcommerceDoc { get; set; }
    }
}
