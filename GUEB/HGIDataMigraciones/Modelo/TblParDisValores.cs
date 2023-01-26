namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblParDisValores
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntModo { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string StrCAjustar { get; set; }

        [StringLength(50)]
        public string StrCAjusteC { get; set; }

        public int? IntVariable { get; set; }

        public bool? IntSucursal { get; set; }

        public bool? IntCCosto { get; set; }

        public bool? IntSubCCosto { get; set; }

        public bool? IntVisible { get; set; }

        public Guid IdSeguridad { get; set; }

        public int IntTipo { get; set; }
    }
}
