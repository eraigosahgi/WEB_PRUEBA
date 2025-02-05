using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class TransaccionOpcionExtra
    {
        public bool ConsecutivoAutomatico { get; set; }
        public string Codigo { get; set; }
        public string Descripcion { get; set; }
        public int Estado { get; set; }
        public int Tipo { get; set; }
        public string TipoNombre { get; set; }
        public int Consecutivo { get; set; }
        public bool Consultar { get; set; }
        public bool Editar { get; set; }
        public bool Ingresar { get; set; }
        public bool Eliminar { get; set; }
        public bool Anular { get; set; }
        public bool Imprimir { get; set; }
        public bool Gestion { get; set; }
        public bool SeguimientoGps { get; set; }

    }
}
