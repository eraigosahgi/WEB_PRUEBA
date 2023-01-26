namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TmpInforme")]
    public partial class TmpInforme
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IdInforme { get; set; }

        [Key]
        [Column(Order = 1, TypeName = "smalldatetime")]
        public DateTime Fecha { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string Linea { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string usuario { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string Sucursal { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string CCosto { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(50)]
        public string SubCCosto { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(50)]
        public string Ci { get; set; }

        [StringLength(200)]
        public string Descripcion { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? Valor1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? Valor2 { get; set; }

        public short? Nivel { get; set; }

        public short? Visible { get; set; }

        [StringLength(50)]
        public string Formato { get; set; }

        [StringLength(50)]
        public string StrNotas { get; set; }
    }
}
