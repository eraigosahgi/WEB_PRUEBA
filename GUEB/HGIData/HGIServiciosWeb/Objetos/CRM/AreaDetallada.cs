using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class AreaDetallada : Area
    {
        public Area Area { get; set;}
        public List<AreaEstados> AreaEstados { get; set; }
        public List<AreaClasificacion> AreaClasificacion { get; set; }

        public AreaDetallada(Area areas, List<AreaEstados> areasEstado, List<AreaClasificacion> areasClasificacion)
        {
            this.CargarFestivos = areas.CargarFestivos;
            this.CodigoArea = areas.CodigoArea;
            this.Descripcion = areas.Descripcion;
            this.DiasLaborales = areas.DiasLaborales;
            //this.fotoarea = areas.fotoarea;
            this.HoraFinal = areas.HoraFinal;
            this.HoraInicio = areas.HoraInicio;
            this.MostrarFotosAgenda = areas.MostrarFotosAgenda;
            this.RecordarCita = areas.RecordarCita;
            this.RecordarCitaAntes = areas.RecordarCitaAntes;
            this.AreaClasificacion = areasClasificacion;
            this.AreaEstados = areasEstado;
        }


    }
}
