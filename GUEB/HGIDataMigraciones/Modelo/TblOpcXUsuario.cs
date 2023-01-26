namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblOpcXUsuario")]
    public partial class TblOpcXUsuario
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Aplicacion { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string Opcion { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(50)]
        public string Usuario { get; set; }

        public bool Activado { get; set; }

        public bool Editar { get; set; }

        public bool Ingresar { get; set; }

        public bool Eliminar { get; set; }

        public bool Anular { get; set; }

        public bool Imprimir { get; set; }

        public bool Gestion { get; set; }

        public bool Servicios { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblOpciones TblOpciones { get; set; }

        public virtual TblUsuarios TblUsuarios { get; set; }
    }
}
