namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TmpSp_Cartera
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntAno { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntPeriodo { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [StringLength(50)]
        public string IntCuota { get; set; }

        public DateTime? DatVencimiento { get; set; }

        public DateTime? DatFecha { get; set; }

        public int? IntEdadDoc { get; set; }

        public int? IntEdadDocDoc { get; set; }

        [StringLength(50)]
        public string StrGrupo { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSaldoI { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSaldoF { get; set; }

        [StringLength(50)]
        public string StrTipoCartera { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(50)]
        public string IntDocRef { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(50)]
        public string StrClase { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntVrDocumento { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntIngresos { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntPagos { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(50)]
        public string StrLocal { get; set; }

        [StringLength(150)]
        public string StrDescripcionLocal { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntIntereses { get; set; }

        [Key]
        [Column(Order = 9)]
        [StringLength(50)]
        public string StrIdVendedor { get; set; }
    }
}
