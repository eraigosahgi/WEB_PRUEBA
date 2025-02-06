using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Area
    {
        public string CodigoArea { get; set; }
        public string Descripcion { get; set; }
        public DateTime HoraInicio { get; set; }
        public DateTime HoraFinal { get; set; }
        public int DiasLaborales { get; set; }
        public bool RecordarCita { get; set; }
        public int RecordarCitaAntes { get; set; }
        public bool MostrarFotosAgenda { get; set; }
        public bool CargarFestivos { get; set; }
        //public System.Data.Linq.Binary FotoArea { get; set; }
    }
}
