namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblTransaccionesRestriccion")]
    public partial class TblTransaccionesRestriccion
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrTransaccion { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntTipo { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrValor { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntValor { get; set; }

        public short IntAccion { get; set; }

        [Required]
        [StringLength(50)]
        public string StrMensaje { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblTransacciones TblTransacciones { get; set; }
    }
}
