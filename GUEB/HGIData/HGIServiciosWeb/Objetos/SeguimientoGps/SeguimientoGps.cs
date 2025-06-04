using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class SeguimientoGps
    {
        public int Identificador { get; set; }
        public int Id { get; set; }
        public System.DateTime Fecha { get; set; }
        public short Accion { get; set; }
        public string Usuario { get; set; }
        public string Transaccion { get; set; }
        public System.Nullable<int> Documento { get; set; }
        public string Latitud { get; set; }
        public string Longitud { get; set; }
        public string Precision { get; set; }
        public string Altura { get; set; }
        public string Velocidad { get; set; }
        public string Curso { get; set; }
        public string Observaciones { get; set; }
        public string DeviceId { get; set; }
        public string Imei { get; set; }
        public Error Error { get; set; }

      // Los convertir están en Ctrl_SeguimientoGps
    }
}
