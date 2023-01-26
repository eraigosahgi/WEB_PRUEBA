namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblNetos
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
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntContrato { get; set; }

        [Key]
        [Column(Order = 5)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntNomina { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValorPagos { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValorDeducciones { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? intValorNetos { get; set; }

        public short? IntFormaPago { get; set; }

        [StringLength(50)]
        public string StrEntidadF { get; set; }

        [StringLength(50)]
        public string StrDocumento { get; set; }

        [StringLength(255)]
        public string StrValorLetras { get; set; }

        public short IntRiesgoAFP { get; set; }

        [StringLength(50)]
        public string StrBancoOr { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntSalario { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblBancos TblBancos { get; set; }

        public virtual TblCalendarioNom TblCalendarioNom { get; set; }

        public virtual TblEmpleados TblEmpleados { get; set; }
    }
}
