namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblOpcExtrasXUsuario")]
    public partial class TblOpcExtrasXUsuario
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntTipo { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string Usuario { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(50)]
        public string StrValor { get; set; }

        [Key]
        [Column(Order = 4)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntValor { get; set; }

        public int IntEstadoDoc { get; set; }

        public bool Activado { get; set; }

        public bool Editar { get; set; }

        public bool Ingresar { get; set; }

        public bool Eliminar { get; set; }

        public bool Anular { get; set; }

        public bool Imprimir { get; set; }

        public bool Gestion { get; set; }

        public bool Seguimiento { get; set; }

        public Guid IdSeguridad { get; set; }
    }
}
