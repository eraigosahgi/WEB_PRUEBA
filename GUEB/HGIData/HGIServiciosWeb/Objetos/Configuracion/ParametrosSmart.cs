using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ParametrosSmart
    {
        public short CodigoEmpresa { get; set; }
        public string TituloFormulario { get; set; }
        public string TextoBoton { get; set; }
        public short VisibilidadDocTercero { get; set; }
        public short VisibilidadEmpresa { get; set; }
        public short VisibilidadCompania { get; set; }
        public string Color { get; set; }
        public int VisibilidadImagenes { get; set; }
        // public System.Data.Linq.Binary Logo { get; set; }
        public string Plantilla { get; set; }
        public List<string> Imagenes { get; set; }
        public int TiempoDesplazamiento { get; set; }
        public string UrlLogo { get; set; }
        public string RutaTerminos { get; set; }
        public bool Actualiza { get; set; }
        public string UrlUsuarioInterno { get; set; }
        public string UrlUsuarioExterno { get; set; }
        public string RutaOtros { get; set; }
        public string DescripcionOtros { get; set; }
        public string RutaManual { get; set; }
        public short PlantillaEcommerce { get; set; }

    }
}
