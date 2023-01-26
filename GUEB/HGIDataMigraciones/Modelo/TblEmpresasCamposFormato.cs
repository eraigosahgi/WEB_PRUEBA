namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblEmpresasCamposFormato")]
    public partial class TblEmpresasCamposFormato
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [StringLength(1000)]
        public string StrCampo1 { get; set; }

        [StringLength(1000)]
        public string StrCampo2 { get; set; }

        public virtual TblEmpresas TblEmpresas { get; set; }
    }
}
