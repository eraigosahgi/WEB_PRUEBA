namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblCartera")]
    public partial class TblCartera
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string IntCuota { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntAno { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntPeriodo { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(50)]
        public string StrGrupo { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(50)]
        public string StrTipoCartera { get; set; }

        public DateTime? DatFecha { get; set; }

        public DateTime? DatVencimiento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorDocumento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValorInicial { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntIntereses { get; set; }

        [StringLength(1)]
        public string StrPrefijo { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblDocumentos TblDocumentos { get; set; }
    }
}
