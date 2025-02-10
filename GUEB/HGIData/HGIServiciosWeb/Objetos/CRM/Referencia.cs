using HGICtrlUtilidades.Recursos;
using HGIData.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HGIData.HGIServiciosWeb
{
    public class Referencia
    {
        public string CodigoMarca { get; set; }
        public string CodigoProveedor { get; set; }
        public string CodigoLinea { get; set; }


        /// <summary>
        /// Convierte un objeto de base de datos a objeto de servicios
        /// </summary>
        /// <param name="objeto_bd" type="TblReferencias">objeto de base de datos</param>
        /// <returns type="Referencia">objeto de servicios</returns>
        public Referencia Convertir(TblReferencias objeto_bd)
        {
            try
            {
                if (objeto_bd == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_bd", "Tblobjeto_bd"));

                Referencia retorno = new Referencia();

                //retorno.CodigoReferencia = objeto_bd.StrIdReferencia;
                //retorno.Descripcion = objeto_bd.StrDescripcion;
                //retorno.Capacidad = objeto_bd.StrCapacidad;
                //retorno.Chasis = objeto_bd.StrChasis;
                //retorno.Control = (objeto_bd.IntControl.HasValue) ? objeto_bd.IntControl.Value : 0;
                //retorno.ControlActual = (objeto_bd.IntControlActual.HasValue) ? objeto_bd.IntControlActual.Value : 0;
                //retorno.Fecha = objeto_bd.DatFecha;
                //retorno.Fecha1 = objeto_bd.DatFecha1;
                //retorno.Fecha2 = objeto_bd.DatFecha2;
                //retorno.Fecha3 = objeto_bd.DatFecha3;
                //retorno.Fecha4 = objeto_bd.DatFecha4;
                retorno.CodigoLinea = objeto_bd.StrLinea;
                retorno.CodigoMarca = objeto_bd.StrMarca;
                //retorno.Mastil = objeto_bd.StrMastil;
                //retorno.Modelo = objeto_bd.StrModelo;
                //retorno.Motor = objeto_bd.StrMotor;
                retorno.CodigoProveedor = objeto_bd.StrProveedor;
                //retorno.Serie = objeto_bd.StrSerie;
                //retorno.TipoCombustible = objeto_bd.StrTipoCombustible;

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
        /// <param name="_objeto_serv" type="Referencia">objeto de servicios</param>
        /// <returns type="TblReferencias">objeto de base de datos</returns>
        public TblReferencias Convertir(Referencia objeto_ws)
        {
            try
            {
                if (objeto_ws == null)
                    throw new ArgumentException(string.Format(RecursoMensajes.ArgumentNullError, "objeto_ws", "Referencia"));

                TblReferencias retorno = new TblReferencias();

                //retorno.StrIdReferencia = objeto_ws.CodigoReferencia;
                //retorno.StrDescripcion = objeto_ws.Descripcion;
                //retorno.StrCapacidad = objeto_ws.Capacidad;
                //retorno.StrChasis = objeto_ws.Chasis;
                //retorno.IntControl = objeto_ws.Control;
                //retorno.IntControlActual = objeto_ws.ControlActual;
                //retorno.DatFecha = objeto_ws.Fecha;
                //retorno.DatFecha1 = objeto_ws.Fecha1;
                //retorno.DatFecha2 = objeto_ws.Fecha2;
                //retorno.DatFecha3 = objeto_ws.Fecha3;
                //retorno.DatFecha4 = objeto_ws.Fecha4;
                retorno.StrLinea = objeto_ws.CodigoLinea;
                retorno.StrMarca = objeto_ws.CodigoMarca;
                //retorno.StrMastil = objeto_ws.Mastil;
                //retorno.StrModelo = objeto_ws.Modelo;
                //retorno.StrMotor = objeto_ws.Motor;
                retorno.StrProveedor = objeto_ws.CodigoProveedor;
                //retorno.StrSerie = objeto_ws.Serie;
                //retorno.StrTipoCombustible = objeto_ws.TipoCombustible;

                return retorno;
            }
            catch (Exception excepcion)
            {
                throw new ApplicationException(excepcion.Message, excepcion.InnerException);
            }
        }
    }
}
