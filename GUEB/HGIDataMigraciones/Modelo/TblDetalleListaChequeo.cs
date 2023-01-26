namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblDetalleListaChequeo")]
    public partial class TblDetalleListaChequeo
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
        public int IntDocumento { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrProducto { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string StrLote { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(50)]
        public string StrTalla { get; set; }

        [Key]
        [Column(Order = 6)]
        [StringLength(50)]
        public string StrColor { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(50)]
        public string IntBodega { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(100)]
        public string StrSerie { get; set; }

        [Key]
        [Column(Order = 9)]
        [StringLength(50)]
        public string StrSerie1 { get; set; }

        [Key]
        [Column(Order = 10)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntItem { get; set; }

        [StringLength(500)]
        public string StrNotas { get; set; }

        [StringLength(500)]
        public string StrDescripcion { get; set; }

        [StringLength(50)]
        public string StrReferencia { get; set; }

        [StringLength(50)]
        public string StrReferencia1 { get; set; }

        [StringLength(50)]
        public string StrPParametro1 { get; set; }

        [StringLength(50)]
        public string StrCaracteristica1 { get; set; }

        [StringLength(50)]
        public string StrCaracteristica2 { get; set; }

        [StringLength(50)]
        public string StrCaracteristica3 { get; set; }

        [StringLength(50)]
        public string StrCaracteristica4 { get; set; }

        [StringLength(50)]
        public string StrCaracteristica5 { get; set; }

        public int Impresiones { get; set; }

        [Required]
        [StringLength(50)]
        public string IntBodegaDes { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTransportador { get; set; }

        [StringLength(50)]
        public string StrContacto { get; set; }

        [StringLength(50)]
        public string StrNGuia { get; set; }

        public DateTime? DatFecha { get; set; }

        public Guid IdSeguridad { get; set; }

        [Required]
        [StringLength(50)]
        public string StrUbicacion { get; set; }

        public virtual TblDetalleDocumentos TblDetalleDocumentos { get; set; }
    }
}
