namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblCambioTurno")]
    public partial class TblCambioTurno
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime DatFecha { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntTurno { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrCaja { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrDispensador { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Required]
        [StringLength(50)]
        public string StrVendedor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntInicial { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntFinal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCalibracion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntCantidad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrUnitario { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntVrTotal { get; set; }

        public int IdTurno { get; set; }

        public short IntCargar { get; set; }

        public short IntCerrado { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
