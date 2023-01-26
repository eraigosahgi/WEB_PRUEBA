namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblEventosAlerta")]
    public partial class TblEventosAlerta
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrTipoEvento { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntNivel { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEstado { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrUsuario { get; set; }

        public bool? BolMail { get; set; }

        public bool? BolAlerta { get; set; }

        public bool? BolTercero { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
