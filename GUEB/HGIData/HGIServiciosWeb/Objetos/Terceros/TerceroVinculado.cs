using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class TerceroVinculado
    {
        public string CodigoTercero { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string CodigoZona { get; set; }
        public string DescripcionZona { get; set; }
        public string CodigoSector { get; set; }
        public string DescripcionSector { get; set; }
        public string CodigoBarrio { get; set; }
        public string DescripcionBarrio { get; set; }
        public string Telefono { get; set; }
        public string CodigoVendedor { get; set; }
        public string NombreVendedor { get; set; }
        public string CodigoEan { get; set; }
        public string Contacto { get; set; }
        public string CodigoBodega { get; set; }
        public string CodigoTipoTercero { get; set; }
        public Error Error { get; set; }

        public TerceroVinculado()
        {
            this.Codigo = "0";
            this.CodigoZona = "01";
            this.CodigoSector = "01";
            this.CodigoBarrio = "0";
            this.CodigoVendedor = "0";
        }
        //Los convertir están en Ctrl_Vinculados
    }
}
