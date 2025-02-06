using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class DocumentoContable
    {
        public short Empresa { get; set; }
        public string IdComprobante { get; set; }
        //public int Documento
        //{
        //    get { return _documento; }
        //    set
        //    {
        //        _documento = value;
        //        if (this._comprobante_detalle != null)
        //        {
        //            foreach (var item in this._comprobante_detalle)
        //            {
        //                item.Documento = value;
        //            }
        //        }
        //    }
        //}
        public short Ano { get; set; }
        public short Periodo { get; set; }
        public System.DateTime Fecha { get; set; }
        public short Tipo { get; set; }
        public decimal Valor { get; set; }
        public short Estado { get; set; }
        public Error Error { get; set; }
        public List<DocumentoContableDetalle> ComprobanteDetalle { get; set; }
        public Guid IdSeguridad { get; set; }

    }
}
