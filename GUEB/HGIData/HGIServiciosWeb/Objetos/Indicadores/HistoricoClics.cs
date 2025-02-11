using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class HistoricoClics
    {
        public int IdConsulta { get; set; }
        public short CodigoEmpresa { get; set; }
        public DateTime FechaConsulta { get; set; }
        public string CodigoUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public short TipoUsuario { get; set; }
        public string CodigoTercero { get; set; }
        public string FiltroBusqueda { get; set; }
        public decimal StockActual { get; set; }
        public decimal StockPromedio { get; set; }
        public decimal CantidadVentas { get; set; }
        public decimal CantidadCompras { get; set; }
        public Nullable<DateTime> FechaInforme { get; set; }
        public string CodigoUsuarioInforme { get; set; }
        public string IdentificadorClic { get; set; }
        public Error Error { get; set; }

        /// <summary>
		/// Convierte un objeto de base de datos a objeto de servicios
		/// </summary>
		/// <param name="TblHistoricoClicks" type="TblHistoricoClicks">objeto de base de datos</param>
		/// <returns type="HistoricoClicks">objeto de servicios</returns>
		public HistoricoClics Convertir(TblHistoricoClics objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "TblHistoricoClics", "HistoricoClics"));

                HistoricoClics retorno = new HistoricoClics();

                retorno.CantidadCompras = objeto_bd.IntCompras;
                retorno.CantidadVentas = objeto_bd.IntVentas;
                retorno.CodigoEmpresa = objeto_bd.IntEmpresa;
                retorno.CodigoTercero = objeto_bd.StrTercero;
                retorno.CodigoUsuario = objeto_bd.StrUsuario;
                retorno.CodigoUsuarioInforme = objeto_bd.StrUsuarioInforme;
                retorno.FechaConsulta = objeto_bd.DatFechaConsulta;
                retorno.FechaInforme = (objeto_bd.DatFechaInforme.HasValue) ? objeto_bd.DatFechaInforme.Value : new DateTime(1900, 01, 01);
                retorno.FiltroBusqueda = objeto_bd.StrFiltroBusqueda;
                retorno.IdConsulta = objeto_bd.IntIdConsulta;
                retorno.NombreUsuario = objeto_bd.TblUsuarios.StrNombre;
                retorno.StockActual = objeto_bd.IntStockActual;
                retorno.TipoUsuario = objeto_bd.IntUsuarioTipo;
                retorno.IdentificadorClic = objeto_bd.StrIdentificadorClic;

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
        /// <param name="registro" type="registro">objeto de servicios</param>
        /// <returns type="TblHistoricoClicks">objeto de base de datos</returns>
        public TblHistoricoClics Convertir(HistoricoClics objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "HistoricoClics", "TblHistoricoClics"));

                TblHistoricoClics retorno = new TblHistoricoClics();

                retorno.IntCompras = objeto_ws.CantidadCompras;
                retorno.IntVentas = objeto_ws.CantidadVentas;
                retorno.IntEmpresa = objeto_ws.CodigoEmpresa;
                retorno.StrTercero = objeto_ws.CodigoTercero;
                retorno.StrUsuario = objeto_ws.CodigoUsuario;
                retorno.StrUsuarioInforme = objeto_ws.CodigoUsuarioInforme;
                retorno.DatFechaConsulta = objeto_ws.FechaConsulta;
                retorno.DatFechaInforme = objeto_ws.FechaInforme;
                retorno.StrFiltroBusqueda = objeto_ws.FiltroBusqueda;
                retorno.IntIdConsulta = objeto_ws.IdConsulta;
                retorno.IntStockActual = objeto_ws.StockActual;
                retorno.IntUsuarioTipo = objeto_ws.TipoUsuario;
                retorno.StrIdentificadorClic = objeto_ws.IdentificadorClic;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }

    }
}
