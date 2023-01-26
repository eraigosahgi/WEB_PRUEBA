namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblVinculados
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(50)]
        public string StrTercero { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(50)]
        public string IntIdVinculado { get; set; }

        [StringLength(150)]
        public string StrNombre { get; set; }

        [StringLength(80)]
        public string StrDireccion { get; set; }

        [StringLength(50)]
        public string StrZona { get; set; }

        [StringLength(50)]
        public string StrSector { get; set; }

        [StringLength(50)]
        public string StrBarrio { get; set; }

        [StringLength(50)]
        public string StrTelefono { get; set; }

        [StringLength(50)]
        public string StrVendedor { get; set; }

        [StringLength(50)]
        public string IntTipoTercero { get; set; }

        [StringLength(50)]
        public string StrContacto { get; set; }

        [StringLength(50)]
        public string StrEan { get; set; }

        public int? IntCupo { get; set; }

        [StringLength(50)]
        public string StrMail { get; set; }

        public Guid IdSeguridad { get; set; }

        public short IntEstado { get; set; }

        [Required]
        [StringLength(50)]
        public string StrBodega { get; set; }

        public virtual TblTerceros TblTerceros { get; set; }

        public virtual TblVendedores TblVendedores { get; set; }
    }
}
