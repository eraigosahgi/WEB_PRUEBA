namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblConDocumentos
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblConDocumentos()
        {
            TblConDetalleDocumentos = new HashSet<TblConDetalleDocumentos>();
        }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrComprobante { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        public short IntAno { get; set; }

        public short IntPeriodo { get; set; }

        public DateTime DatFecha { get; set; }

        public short IntTipo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntValor { get; set; }

        public short IntEstado { get; set; }

        public int Impresiones { get; set; }

        public short IntGestion { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblCalendarioAdm TblCalendarioAdm { get; set; }

        public virtual TblComprobantes TblComprobantes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblConDetalleDocumentos> TblConDetalleDocumentos { get; set; }
    }
}
