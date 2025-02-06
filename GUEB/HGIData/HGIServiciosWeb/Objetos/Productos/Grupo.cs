using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
     public class Grupo
    {
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public string CodigoLinea { get; set; }
        public decimal Porcentaje { get; set; }
        public string Texto { get; set; }
        public string CodigoProducto { get; set; }
        public string CodigoTipoGrupo { get; set; }
        public string CodigoConcepto { get; set; }
        public int Prioridad { get; set; }

    }
}
