using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Banco
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string CCosto { get; set; }
        public short TipoCuenta { get; set; }
        public string NumCuenta { get; set; }
        public string Entidad { get; set; }
        public int Ach { get; set; }
        public string ComercioId { get; set; }
        public string ComercioClave { get; set; }
        public string ComercioIdRuta { get; set; }
        public int ComercioIdPasarela { get; set; }
        public string CodigoServicio { get; set; }
    }
}
