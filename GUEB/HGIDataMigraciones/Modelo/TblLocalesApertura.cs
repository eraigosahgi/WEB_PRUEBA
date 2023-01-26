namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblLocalesApertura")]
    public partial class TblLocalesApertura
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string Local { get; set; }

        [Key]
        [Column(Order = 1)]
        public DateTime Fecha { get; set; }

        public bool? NoAbrio { get; set; }

        public bool? NoCApertura { get; set; }

        public bool? NoCCierre { get; set; }

        [StringLength(50)]
        public string HoraAp { get; set; }

        [StringLength(50)]
        public string Funcionario { get; set; }

        [StringLength(1000)]
        public string Observaciones { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblLocales TblLocales { get; set; }
    }
}
