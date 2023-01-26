namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblImagenes
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrTabla { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrIdCodigo { get; set; }

        [Key]
        [Column(Order = 3)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntOrden { get; set; }

        [StringLength(200)]
        public string StrDescripcion { get; set; }

        public byte[] Imagen { get; set; }

        [Required]
        [StringLength(200)]
        public string StrArchivo { get; set; }

        public DateTime? DatFechaAct { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
