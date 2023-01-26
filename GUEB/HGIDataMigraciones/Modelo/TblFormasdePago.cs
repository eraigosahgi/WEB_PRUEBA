namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblFormasdePago")]
    public partial class TblFormasdePago
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblFormasdePago()
        {
            TblEmpleados = new HashSet<TblEmpleados>();
            TblForPagos = new HashSet<TblForPagos>();
        }

        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntIdFormaPago { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public short? IntFpGrupo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntDescuento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntRetencion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntComision { get; set; }

        public short? IntConsulta { get; set; }

        public short? IntPos { get; set; }

        public short? IntFpPuntosColombia { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCodigoDIAN { get; set; }

        public Guid IdSeguridad { get; set; }

        [Required]
        [StringLength(50)]
        public string StrIdBancoFPago { get; set; }

        public virtual TblBancos TblBancos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblEmpleados> TblEmpleados { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblForPagos> TblForPagos { get; set; }
    }
}
