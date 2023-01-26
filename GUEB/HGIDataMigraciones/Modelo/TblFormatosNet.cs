namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblFormatosNet")]
    public partial class TblFormatosNet
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntIdFormato { get; set; }

        public int? IntTipo { get; set; }

        [StringLength(50)]
        public string StrNombre { get; set; }

        public byte[] ByteFormato { get; set; }

        public byte[] ByteFormato1 { get; set; }

        public byte[] ByteFormato2 { get; set; }

        public short? IntDestino { get; set; }

        public bool BitImprimeCartera { get; set; }

        public bool BitSeparaDoc { get; set; }

        public bool BitDetalleGrupo { get; set; }

        public int IntNroRegistros { get; set; }

        public int IntTipoCartera { get; set; }

        public short IntActualizaValores { get; set; }

        public short IntStickers { get; set; }

        public short IntImprimeImagenes { get; set; }

        public short IntAnexoSoloTr { get; set; }

        public short IntAgrupa { get; set; }

        public short IntAgrupaDetalle { get; set; }

        [StringLength(100)]
        public string StrMarcaAgua { get; set; }

        public int IntNrCopias { get; set; }

        public Guid IdSeguridad { get; set; }

        public byte[] ByteFormatoWeb { get; set; }

        public int IntTipoDiseno { get; set; }
    }
}
