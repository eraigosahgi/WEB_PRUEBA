using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ActividadEconomica
    {
        public string IdActividadEconomica { get; set; }
        public string Descripcion { get; set; }
        public TarifaCREE TarifaCREE { get; set; }

        //Los convertir están en Ctrl_ActividadesEconomicas
    }
}
