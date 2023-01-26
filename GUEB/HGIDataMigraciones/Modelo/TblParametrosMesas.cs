namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblParametrosMesas
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrMesa { get; set; }

        public int IntPosicionY { get; set; }

        public int IntPosicionX { get; set; }

        public int IntAncho { get; set; }

        public int IntAlto { get; set; }

        public byte[] Imagen { get; set; }

        public int IntUnido { get; set; }

        [StringLength(50)]
        public string StrMesaUnida { get; set; }

        public Guid IdSeguridad { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrEstablecimiento { get; set; }
    }
}
