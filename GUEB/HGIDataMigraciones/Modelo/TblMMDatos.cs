namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblMMDatos
    {
        [Key]
        public int IntId { get; set; }

        public int IntEmpresa { get; set; }

        public int IntAno { get; set; }

        [StringLength(50)]
        public string StrFormato { get; set; }

        [StringLength(50)]
        public string StrConcepto { get; set; }

        [StringLength(50)]
        public string StrTipoDoc { get; set; }

        [StringLength(50)]
        public string StrNit { get; set; }

        [StringLength(50)]
        public string StrDv { get; set; }

        [StringLength(150)]
        public string StrPApellido { get; set; }

        [StringLength(50)]
        public string StrSApellido { get; set; }

        [StringLength(50)]
        public string StrPNombre { get; set; }

        [StringLength(50)]
        public string StrSNombre { get; set; }

        [StringLength(150)]
        public string StrRazSocial { get; set; }

        [StringLength(80)]
        public string StrDireccion { get; set; }

        [StringLength(50)]
        public string StrDpto { get; set; }

        [StringLength(50)]
        public string StrMunicipio { get; set; }

        [StringLength(50)]
        public string StrPais { get; set; }

        [StringLength(200)]
        public string StrEmail { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor1 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor2 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor3 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor4 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor5 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor6 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor7 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor8 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor9 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor10 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor11 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor12 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor13 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor14 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor15 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor16 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor17 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor18 { get; set; }

        [StringLength(50)]
        public string StrTipoDoc2 { get; set; }

        [StringLength(50)]
        public string StrNit2 { get; set; }

        [StringLength(50)]
        public string StrDv2 { get; set; }

        [StringLength(150)]
        public string StrPApellido2 { get; set; }

        [StringLength(50)]
        public string StrSApellido2 { get; set; }

        [StringLength(50)]
        public string StrPNombre2 { get; set; }

        [StringLength(50)]
        public string StrSNombre2 { get; set; }

        [StringLength(150)]
        public string StrRazSocial2 { get; set; }

        [StringLength(80)]
        public string StrDireccion2 { get; set; }

        [StringLength(50)]
        public string StrDpto2 { get; set; }

        [StringLength(50)]
        public string StrMunicipio2 { get; set; }

        [StringLength(50)]
        public string StrPais2 { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecha1 { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecha2 { get; set; }

        [Column(TypeName = "date")]
        public DateTime? DatFecha3 { get; set; }

        [StringLength(50)]
        public string StrDpto3 { get; set; }

        public Guid IdSeguridad { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor19 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor20 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor21 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor22 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor23 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor24 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor25 { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntValor26 { get; set; }
    }
}
