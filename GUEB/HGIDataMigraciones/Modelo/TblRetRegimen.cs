namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblRetRegimen
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntTerceroReg { get; set; }

        [Key]
        [Column(Order = 3)]
        public bool IntTerceroResp05 { get; set; }

        [Key]
        [Column(Order = 4)]
        public bool IntTerceroResp07 { get; set; }

        [Key]
        [Column(Order = 5)]
        public bool IntTerceroResp09 { get; set; }

        [Key]
        [Column(Order = 6)]
        public bool IntTerceroGranC { get; set; }

        [Key]
        [Column(Order = 7)]
        public bool IntTerceroAutoR { get; set; }

        public bool? IntIva { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntRetIva { get; set; }

        public bool? BolRetFuente { get; set; }

        public bool? BolRetCree { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntRetIvaSubTotal { get; set; }

        public bool? IntRetIca { get; set; }

        public bool? IntRestaRetFte { get; set; }

        public bool? IntRestaRetIva { get; set; }

        public bool? IntRestaRetIca { get; set; }

        public short IntPersonaReg { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblEmpresas TblEmpresas { get; set; }

        public virtual TblTransacciones TblTransacciones { get; set; }
    }
}
