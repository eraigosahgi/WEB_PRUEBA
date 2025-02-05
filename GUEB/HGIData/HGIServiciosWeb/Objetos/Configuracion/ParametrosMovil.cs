using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class ParametrosMovil
    {
        public short LoteSaldo { get; set; }
        public string LoteDescripcion { get; set; }
        public short TallaSaldo { get; set; }
        public string TallaDescripcion { get; set; }
        public short ColorSaldo { get; set; }
        public string ColorDescripcion { get; set; }
        public short Empresa { get; set; }
        public string SerieDescripcion { get; set; }
        public string SerieValidacion { get; set; }
        public string Serie1Descripcion { get; set; }
        public string Serie1Validacion { get; set; }
        public string Serie2Descripcion { get; set; }
        public string Serie2Validacion { get; set; }
        public string Serie3Descripcion { get; set; }
        public string Serie3Validacion { get; set; }
        public bool EdadPorFechaDocumento { get; set; }
        public short MovilCampo1 { get; set; }
        public short MovilCampo2 { get; set; }
        public short MovilCampo3 { get; set; }
        public short MovilCampo4 { get; set; }
        public string DescripcionParametro1 { get; set; }
        public string DescripcionParametro2 { get; set; }
        public string DescripcionParametro3 { get; set; }
        public string DescripcionParametro4 { get; set; }
        public string DescripcionParametro5 { get; set; }
        public string DescripcionParametro6 { get; set; }
        public string DescripcionDato1 { get; set; }
        public string DescripcionDato2 { get; set; }
        public string DescripcionDato3 { get; set; }
        public short MostrarSaldoCero { get; set; }
        public int TiempoSincronizacionGPS { get; set; }
        public bool EstadoPedidoMovil { get; set; }
        public short DecimalesCantidad { get; set; }

    }
}
