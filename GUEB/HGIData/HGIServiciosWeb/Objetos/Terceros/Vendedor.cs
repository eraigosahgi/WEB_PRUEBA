using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Vendedor
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string CodigoCargo { get; set; }
        private string Cedula { get; set; }
        public string CodigoSupervisor { get; set; }
        public System.Nullable<short> ListaPrecio { get; set; }
        public string CodigoReferencia { get; set; }
        public string Clave { get; set; }
        public System.Nullable<short> Estado { get; set; }
        public string Dato1 { get; set; }
        public Error Error { get; set; }
        public string CodigoSucursal { get; set; }
        public Vendedor()
        {
            this.Codigo = "0";
            this.Nombre = "";
            this.CodigoCargo = "0";
            this.Cedula = "";
            this.CodigoSupervisor = "0";
            this.ListaPrecio = 0;
            this.CodigoReferencia = "0";
            this.Clave = "";
            this.Estado = 1;
            this.Dato1 = "";
        }

    }
}
