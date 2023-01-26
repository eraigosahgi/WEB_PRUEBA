namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblExtensionesDian")]
    public partial class TblExtensionesDian
    {
        [Key]
        [Column(Order = 0)]
        public int IntId { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string IntTransaccion { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntDocumento { get; set; }

        [StringLength(50)]
        public string StrCampo1 { get; set; }

        [StringLength(50)]
        public string StrCampo2 { get; set; }

        [StringLength(50)]
        public string StrCampo3 { get; set; }

        [StringLength(50)]
        public string StrCampo4 { get; set; }

        [StringLength(50)]
        public string StrCampo5 { get; set; }

        [StringLength(50)]
        public string StrCampo6 { get; set; }

        [StringLength(50)]
        public string StrCampo7 { get; set; }

        [StringLength(50)]
        public string StrCampo8 { get; set; }

        [StringLength(50)]
        public string StrCampo9 { get; set; }

        [StringLength(50)]
        public string StrCampo10 { get; set; }

        [StringLength(50)]
        public string StrCampo11 { get; set; }

        [StringLength(50)]
        public string StrCampo12 { get; set; }

        [StringLength(50)]
        public string StrCampo13 { get; set; }

        [StringLength(50)]
        public string StrCampo14 { get; set; }

        [StringLength(50)]
        public string StrCampo15 { get; set; }

        [StringLength(50)]
        public string StrCampo16 { get; set; }

        [StringLength(50)]
        public string StrCampo17 { get; set; }

        [StringLength(50)]
        public string StrCampo18 { get; set; }

        [StringLength(50)]
        public string StrCampo19 { get; set; }

        [StringLength(50)]
        public string StrCampo20 { get; set; }

        [StringLength(50)]
        public string StrCampo21 { get; set; }

        public Guid IdSeguridad { get; set; }

        [StringLength(50)]
        public string StrCampo22 { get; set; }

        [StringLength(50)]
        public string StrCampo23 { get; set; }

        [StringLength(50)]
        public string StrCampo24 { get; set; }

        [StringLength(50)]
        public string StrCampo25 { get; set; }

        [StringLength(50)]
        public string StrCampo26 { get; set; }

        [StringLength(50)]
        public string StrCampo27 { get; set; }

        [StringLength(50)]
        public string StrCampo28 { get; set; }

        [StringLength(50)]
        public string StrCampo29 { get; set; }

        [StringLength(50)]
        public string StrCampo30 { get; set; }

        public virtual TblDocumentos TblDocumentos { get; set; }
    }
}
