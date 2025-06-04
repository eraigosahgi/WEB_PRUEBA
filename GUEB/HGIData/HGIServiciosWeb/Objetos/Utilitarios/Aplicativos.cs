using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb.Objetos.Utilitarios
{
    public class Aplicativos : AplicativosBase
    {
        public string Tercero { get; set; }
        public string Aplicativo { get; set; }
        public int Edicion { get; set; }
        public List<Estaciones> Estaciones { get; set; }

       // Los convertir están en Ctrl_Aplicativos
    }
}
