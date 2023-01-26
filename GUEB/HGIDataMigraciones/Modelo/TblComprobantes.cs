namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblComprobantes
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblComprobantes()
        {
            TblConDocumentos = new HashSet<TblConDocumentos>();
        }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrIdComprobante { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public short? IntManConsecutivo { get; set; }

        public int? IntConsecutivo { get; set; }

        public int? IntInicial { get; set; }

        public int? IntFinal { get; set; }

        public int? IntDiferencia { get; set; }

        [StringLength(50)]
        public string IntRegistros { get; set; }

        public int? IntContFecha { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblConDocumentos> TblConDocumentos { get; set; }
    }
}
