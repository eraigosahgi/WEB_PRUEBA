using HGICtrlUtilidades;
using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Lote
    {
        public string CodigoProducto { get; set; }
        public string NumeroLote { get; set; }
        public string TallaCodigo { get; set; }
        public string TallaDescripcion { get; set; }
        public string ColorCodigo { get; set; }
        public string ColorDescripcion { get; set; }
        public DateTime FechaProducccion { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string Descripcion { get; set; }
        public string Ubicacion { get; set; }
        public string UltimaUbicacion { get; set; }
        public decimal Factor { get; set; }
        public string EAN { get; set; }
        public string SKU { get; set; }
        public decimal Precio { get; set; }
        public Error Error { get; set; }
        public string UsuarioUbico { get; set; }

        /// <summary>
        ///  convierte un objeto de base de datos a un objeto de servicios.
        /// </summary>
        /// <param name="objeto_bd">objeto de tipo TblLotes</param>
        /// <returns>Lote</returns>
        public Lote Convertir(TblLotes objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblLotes", "Lote"));

                Lote retorno = new Lote();

                retorno.ColorCodigo = objeto_bd.StrColor;
                retorno.EAN = objeto_bd.StrEAN;
                retorno.CodigoProducto = objeto_bd.StrProducto;
                retorno.SKU = objeto_bd.StrSKU;
                retorno.TallaCodigo = objeto_bd.StrTalla;
                retorno.Descripcion = objeto_bd.StrDescripcion;
                retorno.Factor = objeto_bd.IntFactor;
                retorno.FechaProducccion = (objeto_bd.DatProduccion.HasValue) ? objeto_bd.DatProduccion.Value : Cl_Fecha.GetFecha();
                retorno.FechaVencimiento = (objeto_bd.DatVencimiento.HasValue) ? objeto_bd.DatVencimiento.Value : Cl_Fecha.GetFecha();
                retorno.NumeroLote = objeto_bd.StrLote;
                retorno.Precio = objeto_bd.IntPrecio;
                retorno.Ubicacion = objeto_bd.StrUbicacion;
                retorno.UltimaUbicacion = objeto_bd.StrUltUbicacion;
                retorno.UsuarioUbico = objeto_bd.StrUsuarioUbico;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

        /// <summary>
        /// Convierte un objeto de servicios a objeto de base de datos
        /// </summary>
        /// <param name="objeto_ws">objeto de tipo Lote</param>
        /// <returns>TblLotes</returns>
        public TblLotes Convertir(Lote objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "Lote", "TblLotes"));


                TblLotes retorno = new TblLotes();

                retorno.StrColor = objeto_ws.ColorCodigo;
                retorno.StrEAN = objeto_ws.EAN;
                retorno.StrProducto = objeto_ws.CodigoProducto;
                retorno.StrSKU = objeto_ws.SKU;
                retorno.StrTalla = objeto_ws.TallaCodigo;
                retorno.StrDescripcion = objeto_ws.Descripcion;
                retorno.IntFactor = objeto_ws.Factor;
                retorno.DatProduccion = objeto_ws.FechaProducccion;
                retorno.DatVencimiento = objeto_ws.FechaVencimiento;
                retorno.StrLote = objeto_ws.NumeroLote;
                retorno.IntPrecio = objeto_ws.Precio;
                retorno.StrUbicacion = objeto_ws.Ubicacion;
                retorno.StrUltUbicacion = objeto_ws.UltimaUbicacion;
                retorno.StrUsuarioUbico = objeto_ws.UsuarioUbico;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
