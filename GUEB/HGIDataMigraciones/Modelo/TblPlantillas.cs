namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblPlantillas
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(100)]
        public string Informe { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string Usuario { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Aplicacion { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string Plantilla { get; set; }

        [StringLength(100)]
        public string Titulo { get; set; }

        [StringLength(50)]
        public string StrFuenteNom { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? IntFuenteTam { get; set; }

        public bool AgrupaSeccion { get; set; }

        public bool? Agrupa11 { get; set; }

        public bool? Agrupa21 { get; set; }

        public bool? Agrupa31 { get; set; }

        public bool? Agrupa41 { get; set; }

        public bool? Agrupa51 { get; set; }

        public bool? Agrupa61 { get; set; }

        public bool? Agrupa71 { get; set; }

        public bool? Agrupa81 { get; set; }

        public bool? Agrupa91 { get; set; }

        public bool? Muestra1 { get; set; }

        public bool? Muestra2 { get; set; }

        public bool? Muestra3 { get; set; }

        public bool? Muestra4 { get; set; }

        public bool? Muestra5 { get; set; }

        public bool? Muestra6 { get; set; }

        public bool? Muestra7 { get; set; }

        public bool? Muestra8 { get; set; }

        public bool? Muestra9 { get; set; }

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
        public string StrOrden1 { get; set; }

        [StringLength(50)]
        public string StrOrden2 { get; set; }

        [StringLength(50)]
        public string StrOrden3 { get; set; }

        [StringLength(50)]
        public string StrOrden4 { get; set; }

        [StringLength(50)]
        public string StrOrden5 { get; set; }

        [StringLength(50)]
        public string StrOrden6 { get; set; }

        [StringLength(50)]
        public string StrOrden7 { get; set; }

        [StringLength(50)]
        public string StrOrden8 { get; set; }

        [StringLength(50)]
        public string StrOrden9 { get; set; }

        public short? IntOrden1 { get; set; }

        public short? IntOrden2 { get; set; }

        public short? IntOrden3 { get; set; }

        public short? IntOrden4 { get; set; }

        public short? IntOrden5 { get; set; }

        public short? IntOrden6 { get; set; }

        public short? IntOrden7 { get; set; }

        public short? IntOrden8 { get; set; }

        public short? IntOrden9 { get; set; }

        public int? IntAlto1 { get; set; }

        public int? IntAlto2 { get; set; }

        public int? IntAlto3 { get; set; }

        public int? IntAlto4 { get; set; }

        public int? IntAlto5 { get; set; }

        public int? IntAlto6 { get; set; }

        public int? IntAlto7 { get; set; }

        public int? IntAlto8 { get; set; }

        public int? IntAlto9 { get; set; }

        public short? IntSp1 { get; set; }

        public short? IntSp2 { get; set; }

        public short? IntSp3 { get; set; }

        public short? IntSp4 { get; set; }

        public short? IntSp5 { get; set; }

        public short? IntSp6 { get; set; }

        public short? IntSp7 { get; set; }

        public short? IntSp8 { get; set; }

        public short? IntSp9 { get; set; }

        public int? IntBorde1 { get; set; }

        public int? IntBorde2 { get; set; }

        public int? IntBorde3 { get; set; }

        public int? IntBorde4 { get; set; }

        public int? IntBorde5 { get; set; }

        public int? IntBorde6 { get; set; }

        public int? IntBorde7 { get; set; }

        public int? IntBorde8 { get; set; }

        public int? IntBorde9 { get; set; }

        public string StrTexto1 { get; set; }

        public string StrTexto2 { get; set; }

        public string StrTexto3 { get; set; }

        public string StrTexto4 { get; set; }

        public string StrTexto5 { get; set; }

        public string StrTexto6 { get; set; }

        public string StrTexto7 { get; set; }

        public string StrTexto8 { get; set; }

        public string StrTexto9 { get; set; }

        public short? IntRepite1 { get; set; }

        public short? IntRepite2 { get; set; }

        public short? IntRepite3 { get; set; }

        public short? IntRepite4 { get; set; }

        public short? IntRepite5 { get; set; }

        public short? IntRepite6 { get; set; }

        public short? IntRepite7 { get; set; }

        public short? IntRepite8 { get; set; }

        public short? IntRepite9 { get; set; }

        [StringLength(50)]
        public string StrCol1 { get; set; }

        [StringLength(50)]
        public string StrCol2 { get; set; }

        [StringLength(50)]
        public string StrCol3 { get; set; }

        [StringLength(50)]
        public string StrCol4 { get; set; }

        [StringLength(50)]
        public string StrCol5 { get; set; }

        [StringLength(50)]
        public string StrCol6 { get; set; }

        [StringLength(50)]
        public string StrCol7 { get; set; }

        [StringLength(50)]
        public string StrCol8 { get; set; }

        [StringLength(50)]
        public string StrCol9 { get; set; }

        [StringLength(50)]
        public string StrCol10 { get; set; }

        public int? IntAnchoCol1 { get; set; }

        public int? IntAnchoCol2 { get; set; }

        public int? IntAnchoCol3 { get; set; }

        public int? IntAnchoCol4 { get; set; }

        public int? IntAnchoCol5 { get; set; }

        public int? IntAnchoCol6 { get; set; }

        public int? IntAnchoCol7 { get; set; }

        public int? IntAnchoCol8 { get; set; }

        public int? IntAnchoCol9 { get; set; }

        public int? IntAnchoCol10 { get; set; }

        public string StrTxt1 { get; set; }

        public string StrTxt2 { get; set; }

        public string StrTxt3 { get; set; }

        public string StrTxt4 { get; set; }

        public string StrTxt5 { get; set; }

        public string StrTxt6 { get; set; }

        public string StrTxt7 { get; set; }

        public string StrTxt8 { get; set; }

        public string StrTxt9 { get; set; }

        public int? IntChk1 { get; set; }

        public int? IntChk2 { get; set; }

        public int? IntChk3 { get; set; }

        public int? IntChk4 { get; set; }

        public int? IntChk5 { get; set; }

        public int? IntChk6 { get; set; }

        public int? IntChk7 { get; set; }

        public int? IntChk8 { get; set; }

        public int? IntChk9 { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
