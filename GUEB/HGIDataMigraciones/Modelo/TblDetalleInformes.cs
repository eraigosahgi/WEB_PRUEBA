namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblDetalleInformes
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntInforme { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrLinea { get; set; }

        [StringLength(50)]
        public string StrCInicial { get; set; }

        [StringLength(50)]
        public string StrCFinal { get; set; }

        [StringLength(50)]
        public string StrCInicialNIIF { get; set; }

        [StringLength(50)]
        public string StrCFinalNIIF { get; set; }

        public short? IntNivel { get; set; }

        [StringLength(200)]
        public string StrDescripcion { get; set; }

        public short? IntSigno { get; set; }

        public short? IntVer { get; set; }

        [StringLength(1)]
        public string StrDetalle { get; set; }

        public short? IntCreDeb { get; set; }

        public short? BitDetalle { get; set; }

        [StringLength(50)]
        public string StrFormato { get; set; }

        [StringLength(50)]
        public string StrNotas { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblInformes TblInformes { get; set; }
    }
}
