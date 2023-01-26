namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblCorreosEnvio")]
    public partial class TblCorreosEnvio
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(200)]
        public string StrIdMail { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string StrCampania { get; set; }

        [Required]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [StringLength(200)]
        public string StrApellido { get; set; }

        [StringLength(200)]
        public string StrNombre { get; set; }

        [StringLength(200)]
        public string StrEmpresa { get; set; }

        [StringLength(200)]
        public string StrResultado { get; set; }

        public short? IntResultado { get; set; }

        public DateTime? DatFecha { get; set; }

        [StringLength(200)]
        public string StrIdServidor { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }
    }
}
