namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblTipoProcesoPuntosColombia")]
    public partial class TblTipoProcesoPuntosColombia
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntTipoTransaccion { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
