namespace HGIDataMigraciones.Modelo
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class TblAreas
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public TblAreas()
        {
            TblAgendaEstados = new HashSet<TblAgendaEstados>();
        }

        [Key]
        [StringLength(50)]
        public string StrIdArea { get; set; }

        [StringLength(50)]
        public string StrDescripcion { get; set; }

        public DateTime? DatHoraInicio { get; set; }

        public DateTime? DatHoraFinal { get; set; }

        public int? IntDiasLaborales { get; set; }

        public bool? BitRecordarCitas { get; set; }

        public int? IntRecordarCitasAntes { get; set; }

        public bool? BitMostrarFotosAgenda { get; set; }

        public bool? BitCargarFestivos { get; set; }

        public byte[] FotoArea { get; set; }

        public Guid IdSeguridad { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TblAgendaEstados> TblAgendaEstados { get; set; }
    }
}
