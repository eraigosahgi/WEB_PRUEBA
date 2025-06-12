using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class UsuarioDetallado : Usuario
    {
        public List<Bodega> ListaBodegas { get; set; }
        public List<TerceroTipo> ListaTerceroTipo { get; set; }
        public List<TransaccionOpcionExtra> ListaTransaccionesExtra { get; set; }
        public List<Tercero> ListaTerceros { get; set; }
        public Tercero DatosTerceroSmart { get; set; }
    }
}
