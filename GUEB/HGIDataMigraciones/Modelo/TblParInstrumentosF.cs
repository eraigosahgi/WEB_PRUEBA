namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblParInstrumentosF")]
    public partial class TblParInstrumentosF
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntTipo { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrCuentaOrigen { get; set; }

        public int IntTiempo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntTasa { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaDebito { get; set; }

        [Required]
        [StringLength(50)]
        public string StrCuentaCredito { get; set; }

        [StringLength(50)]
        public string StrDetalle { get; set; }

        public bool BolAplica { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
