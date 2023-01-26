namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblTareasParametros
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrIdTarea { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int IntIdParametro { get; set; }

        [Required]
        public string StrValor { get; set; }

        public Guid IdSeguridad { get; set; }

        public virtual TblTareas TblTareas { get; set; }
    }
}
