namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("DSysAudit")]
    public partial class DSysAudit
    {
        [Key]
        public int IntID { get; set; }

        [StringLength(50)]
        public string Tipo { get; set; }

        [StringLength(50)]
        public string Tabla { get; set; }

        public string CampoClave { get; set; }

        public string ValorClave { get; set; }

        public string Campo { get; set; }

        public string VrAnt { get; set; }

        public string VrNuevo { get; set; }

        public DateTime? Fecha { get; set; }

        [StringLength(50)]
        public string Usuario { get; set; }

        [StringLength(50)]
        public string Aplicacion { get; set; }

        [StringLength(50)]
        public string Maquina { get; set; }
    }
}
