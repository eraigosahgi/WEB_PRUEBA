using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.HGIServiciosWeb.Objetos.Utilitarios;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class AplicacionesDetallada : AplicativosBase
    {
        public Tercero Tercero { get; set; }
        public string TipoIdentificacion { get; set; }
        public short Dv { get; set; }
        public string RazonSocial { get; set; }
        public string NitTercero { get; set; }
        public string NombreAplicativo { get; set; }
        public string NombreEdicion { get; set; }
        public string Aplicativo { get; set; }
        public int Edicion { get; set; }
        public List<Estaciones> Estaciones { get; set; }

        //Los convertir están en Ctrl_Aplicativos

    }
}
