namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblMMParametros
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrFormato { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrConcepto { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntCol { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrCuenta { get; set; }

        [StringLength(50)]
        public string StrCuentaF { get; set; }

        public int IntTipo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal IntTope { get; set; }

        public bool BitActiva { get; set; }

        public bool BitCambiaSigno { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblMMConceptos TblMMConceptos { get; set; }

        public virtual TblMMFormatos TblMMFormatos { get; set; }
    }
}
