namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblTiposRecibo")]
    public partial class TblTiposRecibo
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntidTipoRecibo { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public int? IntConsecutivo { get; set; }

        [StringLength(2)]
        public string StrAbreviatura { get; set; }

        public short? IntTipo { get; set; }

        public short? IntVisible { get; set; }

        public short? IntFormato { get; set; }

        public short? IntFormato1 { get; set; }

        public short? IntContConsecutivo { get; set; }

        public short? IntNit { get; set; }

        public short? IntDetalle { get; set; }

        public short? IntBase { get; set; }

        public short? IntCuenta { get; set; }

        public short? IntTerceroDefecto { get; set; }

        public short? IntOperacion { get; set; }

        [StringLength(1)]
        public string StrPrefijo { get; set; }

        [StringLength(50)]
        public string IntTipoReciboAux { get; set; }

        public short? IntResta { get; set; }

        public int? IntInicial { get; set; }

        public int? IntFinal { get; set; }

        public int? IntDiferencia { get; set; }

        [StringLength(50)]
        public string IntRegistros { get; set; }

        public short? IntContFecha { get; set; }

        public short? IntCambiar { get; set; }

        public short? IntCuadre { get; set; }

        public short? IntBeneficiario { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
