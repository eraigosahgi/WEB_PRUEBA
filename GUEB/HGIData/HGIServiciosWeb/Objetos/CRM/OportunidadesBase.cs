using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class OportunidadesBase
    {
        public string CodigoOportunidad { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public string Contacto { get; set; }
        public string Interes { get; set; }
        public DateTime Fecha { get; set; }
        public System.Nullable<System.DateTime> FechaCierreEst { get; set; }
        public System.Nullable<decimal> Satisfaccion { get; set; }
        public System.Nullable<int> Presupuesto { get; set; }
        public System.Nullable<System.DateTime> FechaCierre { get; set; }
        public string Contacto2 { get; set; }
        public string TelefonolContacto2 { get; set; }
        public int Empresa { get; set; }
        public string Observaciones { get; set; }
        public Guid IdSeguridad { get; set; }
        public Error Error { get; set; }
    }
}
