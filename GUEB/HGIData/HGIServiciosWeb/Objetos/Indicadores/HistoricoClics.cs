using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class HistoricoClics 
    {
        public int IdConsulta { get; set; }
        public short CodigoEmpresa { get; set; }
        public DateTime FechaConsulta { get; set; }
        public string CodigoUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public short TipoUsuario { get; set; }
        public string CodigoTercero { get; set; }
        public string FiltroBusqueda { get; set; }
        public decimal StockActual { get; set; }
        public decimal StockPromedio { get; set; }
        public decimal CantidadVentas { get; set; }
        public decimal CantidadCompras { get; set; }
        public Nullable<DateTime> FechaInforme { get; set; }
        public string CodigoUsuarioInforme { get; set; }
        public string IdentificadorClic { get; set; }
        public Error Error { get; set; }

        //Los Convertir están en Ctrl_HistoricoClics
    }
}
