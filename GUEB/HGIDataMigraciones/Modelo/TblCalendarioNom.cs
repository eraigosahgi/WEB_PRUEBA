namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("TblCalendarioNom")]
    public partial class TblCalendarioNom
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblCalendarioNom()
        {
            TblDeducciones = new HashSet<TblDeducciones>();
            TblLiquidacion = new HashSet<TblLiquidacion>();
            TblNetos = new HashSet<TblNetos>();
            TblNovedadesG = new HashSet<TblNovedadesG>();
            TblNovedadesP = new HashSet<TblNovedadesP>();
            TblPagosEmpleado = new HashSet<TblPagosEmpleado>();
            TblSaldosNom = new HashSet<TblSaldosNom>();
        }

        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntEmpresa { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntAno { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public short IntPeriodo { get; set; }

        public DateTime? DatFechaInicial { get; set; }

        public DateTime? DatFechaFinal { get; set; }

        public short? IntHoras { get; set; }

        public short? IntMes { get; set; }

        public short? IntEvento { get; set; }

        public short? IntDias { get; set; }

        public short? IntFestivos { get; set; }

        public short? IntHorasBaseTL { get; set; }

        public short? IntFestivosTL { get; set; }

        [StringLength(100)]
        public string StrTexto1 { get; set; }

        [StringLength(100)]
        public string StrTexto2 { get; set; }

        public int? IntNovedadesP { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblDeducciones> TblDeducciones { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblLiquidacion> TblLiquidacion { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblNetos> TblNetos { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblNovedadesG> TblNovedadesG { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblNovedadesP> TblNovedadesP { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblPagosEmpleado> TblPagosEmpleado { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblSaldosNom> TblSaldosNom { get; set; }
    }
}
