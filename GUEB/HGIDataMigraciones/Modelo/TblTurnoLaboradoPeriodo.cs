namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblTurnoLaboradoPeriodo")]
    public partial class TblTurnoLaboradoPeriodo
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
        [StringLength(50)]
        public string StrPuesto { get; set; }

        public int? IntDia1 { get; set; }

        public int? IntDia2 { get; set; }

        public int? IntDia3 { get; set; }

        public int? IntDia4 { get; set; }

        public int? IntDia5 { get; set; }

        public int? IntDia6 { get; set; }

        public int? IntDia7 { get; set; }

        public int? IntDia8 { get; set; }

        public int? IntDia9 { get; set; }

        public int? IntDia10 { get; set; }

        public int? IntDia11 { get; set; }

        public int? IntDia12 { get; set; }

        public int? IntDia13 { get; set; }

        public int? IntDia14 { get; set; }

        public int? IntDia15 { get; set; }

        public int? IntDia16 { get; set; }

        public int? IntDia17 { get; set; }

        public int? IntDia18 { get; set; }

        public int? IntDia19 { get; set; }

        public int? IntDia20 { get; set; }

        public int? IntDia21 { get; set; }

        public int? IntDia22 { get; set; }

        public int? IntDia23 { get; set; }

        public int? IntDia24 { get; set; }

        public int? IntDia25 { get; set; }

        public int? IntDia26 { get; set; }

        public int? IntDia27 { get; set; }

        public int? IntDia28 { get; set; }

        public int? IntDia29 { get; set; }

        public int? IntDia30 { get; set; }

        public int? IntDia31 { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblPuesto TblPuesto { get; set; }
    }
}
