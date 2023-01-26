namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblTiempoLaboradoD")]
    public partial class TblTiempoLaboradoD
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
        public string StrEmpleado { get; set; }

        [Key]
        [Column(Order = 4)]
        public DateTime DatFecha { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntSemana { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntHorasOD { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntHorasON { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntHorasFD { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntHorasFN { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntHorasED { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntHorasEN { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntHorasEFD { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntHorasEFN { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
