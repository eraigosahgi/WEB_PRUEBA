using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ParametrosCia
    {
        public int Compania { get; set; }
        public string RutaPublica { get; set; }
        public string Usuario { get; set; }
        public string Clave { get; set; }
        public int TPProductos { get; set; }
        public int TPImgProductos { get; set; }
        public int TPDocumentos { get; set; }
        public int ListaPreciosDefecto { get; set; }
        public int EmpresaDocumento { get; set; }
        public string TransaccionDocumento { get; set; }
        public string TerceroDocumento { get; set; }
        public string VendedorDocumento { get; set; }
        public string BodegaDocumento { get; set; }
        public string UsuarioHgi { get; set; }
        public Transaccion Transaccion { get; set; }

        //Los convertir están en Ctrl_Compania
    }
}
